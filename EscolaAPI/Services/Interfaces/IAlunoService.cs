using EscolaAPI.Dtos.Aluno;

namespace EscolaAPI.Services.Interfaces
{
    public interface IAlunoService
    {
        Task<IEnumerable<AlunoDto>> GetAllAsync();
        Task<IEnumerable<AlunoDto>> GetByTurmaAsync(int turmaId);
        Task<AlunoDto?> GetByIdAsync(int id);
        Task<AlunoDto> CriarAsync(CriarAlunoDto dto);
        Task<AlunoDto?> AtualizarAsync(int id, AtualizarAlunoDto dto);
        Task<bool> DeletarAsync(int id);
    }
}
