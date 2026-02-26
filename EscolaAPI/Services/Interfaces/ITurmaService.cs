using EscolaAPI.Dtos.Turma;

namespace EscolaAPI.Services.Interfaces
{
    public interface ITurmaService
    {
        Task<IEnumerable<TurmaDto>> GetAllAsync();
        Task<IEnumerable<TurmaDto>> GetByAnoAsync(int ano);
        Task<IEnumerable<TurmaDto>> GetByProfessorAsync(int professorId);
        Task<TurmaDto?> GetByIdAsync(int id);
        Task<TurmaDto> CriarAsync(CriarTurmaDto dto);
        Task<TurmaDto?> AtualizarAsync(int id, AtualizarTurmaDto dto);
        Task<bool> DeletarAsync(int id);
    }
}
