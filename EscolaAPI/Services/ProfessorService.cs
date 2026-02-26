using EscolaAPI.Data;
using EscolaAPI.Dtos.Professor;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Interfaces;
using EscolaAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EscolaAPI.Services
{
    public class ProfessorService : IProfessorService
    {
        private readonly IProfessorRepository _professorRepo;
        private readonly AppDbContext _context;

        public ProfessorService(IProfessorRepository professorRepo, AppDbContext context)
        {
            _professorRepo = professorRepo;
            _context = context;
        }

        public async Task<IEnumerable<ProfessorDto>> GetAllAsync()
        {
            var professores = await _professorRepo.GetAllAsync();
            return professores.Select(MapToDto);
        }

        public async Task<ProfessorDto?> GetByIdAsync(int id)
        {
            var professor = await _professorRepo.GetComDetalhesAsync(id);
            return professor == null ? null : MapToDto(professor);
        }

        public async Task<ProfessorDto> CriarAsync(CriarProfessorDto dto)
        {
            var professor = new Professor { Nome = dto.Nome };
            await _professorRepo.AddAsync(professor);
            await _professorRepo.SaveChangesAsync();
            return new ProfessorDto { Id = professor.Id, Nome = professor.Nome };
        }

        public async Task<bool> DeletarAsync(int id)
        {
            var professor = await _professorRepo.GetByIdAsync(id);
            if (professor == null) return false;

            await _professorRepo.DeleteAsync(professor);
            await _professorRepo.SaveChangesAsync();
            return true;
        }

        public async Task VincularTurmaComponenteAsync(int professorId, VincularTurmaComponenteDto dto)
        {
            // Busca a turma para saber o tipo de avaliação da série
            var turma = await _context.Turmas
                .Include(t => t.Serie)
                .FirstOrDefaultAsync(t => t.Id == dto.TurmaId)
                ?? throw new KeyNotFoundException("Turma não encontrada.");

            // Maternal não precisa de componente
            if (turma.Serie.TipoAvaliacao == TipoAvaliacao.RelatorioDescritivo
                && dto.ComponenteCurricularId != null)
                throw new InvalidOperationException(
                    "Turmas com avaliação descritiva não possuem componentes curriculares.");

            // Fundamental precisa de componente
            if (turma.Serie.TipoAvaliacao == TipoAvaliacao.Notas
                && dto.ComponenteCurricularId == null)
                throw new InvalidOperationException(
                    "Turmas com avaliação por notas precisam informar o componente curricular.");

            var jaVinculado = await _context.ProfessorTurmaComponentes.AnyAsync(p =>
                p.ProfessorId == professorId &&
                p.TurmaId == dto.TurmaId &&
                p.ComponenteCurricularId == dto.ComponenteCurricularId);

            if (jaVinculado)
                throw new InvalidOperationException("Vínculo já existe.");

            _context.ProfessorTurmaComponentes.Add(new ProfessorTurmaComponente
            {
                ProfessorId = professorId,
                TurmaId = dto.TurmaId,
                ComponenteCurricularId = dto.ComponenteCurricularId
            });

            await _context.SaveChangesAsync();
        }

        public async Task DesvincularTurmaComponenteAsync(int professorId, int turmaId, int componenteId)
        {
            var vinculo = await _context.ProfessorTurmaComponentes.FirstOrDefaultAsync(p =>
                p.ProfessorId == professorId &&
                p.TurmaId == turmaId &&
                p.ComponenteCurricularId == componenteId)
                ?? throw new KeyNotFoundException("Vínculo não encontrado.");

            _context.ProfessorTurmaComponentes.Remove(vinculo);
            await _context.SaveChangesAsync();
        }

        private static ProfessorDto MapToDto(Professor p) => new()
        {
            Id = p.Id,
            Nome = p.Nome,
            TurmasComponentes = p.TurmasComponentes.Select(tc => new TurmaComponenteDto
            {
                TurmaId = tc.TurmaId,
                TurmaNome = tc.Turma?.Nome ?? string.Empty,
                SerieNome = tc.Turma?.Serie?.Nome ?? string.Empty,
                ComponenteId = tc.ComponenteCurricularId,        // int? agora
                ComponenteNome = tc.ComponenteCurricular?.Nome ?? string.Empty
            }).ToList()
        };
    }
}
