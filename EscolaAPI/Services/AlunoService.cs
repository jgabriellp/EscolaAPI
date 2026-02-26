using EscolaAPI.Dtos.Aluno;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Interfaces;
using EscolaAPI.Services.Interfaces;

namespace EscolaAPI.Services
{
    public class AlunoService : IAlunoService
    {
        private readonly IAlunoRepository _alunoRepo;
        private readonly ITurmaRepository _turmaRepo;

        public AlunoService(IAlunoRepository alunoRepo, ITurmaRepository turmaRepo)
        {
            _alunoRepo = alunoRepo;
            _turmaRepo = turmaRepo;
        }

        public async Task<IEnumerable<AlunoDto>> GetAllAsync()
        {
            var alunos = await _alunoRepo.GetAllAsync();
            return alunos.Select(a => MapToDto(a));
        }

        public async Task<IEnumerable<AlunoDto>> GetByTurmaAsync(int turmaId)
        {
            var alunos = await _alunoRepo.GetByTurmaAsync(turmaId);
            return alunos.Select(a => MapToDto(a));
        }

        public async Task<AlunoDto?> GetByIdAsync(int id)
        {
            var aluno = await _alunoRepo.GetComDetalhesAsync(id);
            return aluno == null ? null : MapToDto(aluno);
        }

        public async Task<AlunoDto> CriarAsync(CriarAlunoDto dto)
        {
            var turma = await _turmaRepo.GetByIdAsync(dto.TurmaId)
                ?? throw new KeyNotFoundException("Turma não encontrada.");

            if (dto.Matricula != null && await _alunoRepo.MatriculaExisteAsync(dto.Matricula))
                throw new InvalidOperationException("Matrícula já cadastrada.");

            var aluno = new Aluno
            {
                Nome = dto.Nome,
                DataNascimento = dto.DataNascimento,
                Matricula = dto.Matricula,
                TurmaId = dto.TurmaId
            };

            await _alunoRepo.AddAsync(aluno);
            await _alunoRepo.SaveChangesAsync();

            return MapToDto(aluno, turma);
        }

        public async Task<AlunoDto?> AtualizarAsync(int id, AtualizarAlunoDto dto)
        {
            var aluno = await _alunoRepo.GetByIdAsync(id);
            if (aluno == null) return null;

            var turma = await _turmaRepo.GetByIdAsync(dto.TurmaId)
                ?? throw new KeyNotFoundException("Turma não encontrada.");

            aluno.Nome = dto.Nome;
            aluno.DataNascimento = dto.DataNascimento;
            aluno.Matricula = dto.Matricula;
            aluno.TurmaId = dto.TurmaId;

            await _alunoRepo.UpdateAsync(aluno);
            await _alunoRepo.SaveChangesAsync();

            return MapToDto(aluno, turma);
        }

        public async Task<bool> DeletarAsync(int id)
        {
            var aluno = await _alunoRepo.GetByIdAsync(id);
            if (aluno == null) return false;

            await _alunoRepo.DeleteAsync(aluno);
            await _alunoRepo.SaveChangesAsync();
            return true;
        }

        private static AlunoDto MapToDto(Aluno a, Turma? turma = null) => new()
        {
            Id = a.Id,
            Nome = a.Nome,
            DataNascimento = a.DataNascimento,
            Matricula = a.Matricula,
            TurmaId = a.TurmaId,
            TurmaNome = turma?.Nome ?? a.Turma?.Nome ?? string.Empty,
            SerieNome = turma?.Serie?.Nome ?? a.Turma?.Serie?.Nome ?? string.Empty
        };
    }
}
