using EscolaAPI.Data;
using EscolaAPI.Dtos.Turma;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Interfaces;
using EscolaAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EscolaAPI.Services
{
    public class TurmaService : ITurmaService
    {
        private readonly ITurmaRepository _turmaRepo;
        private readonly AppDbContext _context;

        public TurmaService(ITurmaRepository turmaRepo, AppDbContext context)
        {
            _turmaRepo = turmaRepo;
            _context = context;
        }

        public async Task<IEnumerable<TurmaDto>> GetAllAsync()
        {
            var turmas = await _turmaRepo.GetAllAsync();
            return turmas.Select(MapToDto);
        }

        public async Task<IEnumerable<TurmaDto>> GetByAnoAsync(int ano)
        {
            var turmas = await _turmaRepo.GetByAnoAsync(ano);
            return turmas.Select(MapToDto);
        }

        public async Task<IEnumerable<TurmaDto>> GetByProfessorAsync(int professorId)
        {
            var turmas = await _turmaRepo.GetByProfessorAsync(professorId);
            return turmas.Select(MapToDto);
        }

        public async Task<TurmaDto?> GetByIdAsync(int id)
        {
            var turma = await _turmaRepo.GetComAlunosAsync(id);
            return turma == null ? null : MapToDto(turma);
        }

        public async Task<TurmaDto> CriarAsync(CriarTurmaDto dto)
        {
            var serieExiste = await _context.Series.AnyAsync(s => s.Id == dto.SerieId);
            if (!serieExiste)
                throw new KeyNotFoundException("Série não encontrada.");

            var turma = new Turma
            {
                Nome = dto.Nome,
                Ano = dto.Ano,
                SerieId = dto.SerieId
            };

            await _turmaRepo.AddAsync(turma);
            await _turmaRepo.SaveChangesAsync();

            return MapToDto(turma);
        }

        public async Task<TurmaDto?> AtualizarAsync(int id, AtualizarTurmaDto dto)
        {
            var turma = await _turmaRepo.GetByIdAsync(id);
            if (turma == null) return null;

            turma.Nome = dto.Nome;
            turma.Ano = dto.Ano;
            turma.SerieId = dto.SerieId;

            await _turmaRepo.UpdateAsync(turma);
            await _turmaRepo.SaveChangesAsync();

            return MapToDto(turma);
        }

        public async Task<bool> DeletarAsync(int id)
        {
            var turma = await _turmaRepo.GetByIdAsync(id);
            if (turma == null) return false;

            await _turmaRepo.DeleteAsync(turma);
            await _turmaRepo.SaveChangesAsync();
            return true;
        }

        private static TurmaDto MapToDto(Turma t) => new()
        {
            Id = t.Id,
            Nome = t.Nome,
            Ano = t.Ano,
            SerieId = t.SerieId,
            SerieNome = t.Serie?.Nome ?? string.Empty,
            TipoAvaliacao = t.Serie?.TipoAvaliacao ?? TipoAvaliacao.Notas,
            TotalAlunos = t.Alunos?.Count ?? 0
        };
    }
}
