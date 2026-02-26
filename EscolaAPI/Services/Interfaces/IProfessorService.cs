using EscolaAPI.Dtos.Professor;

namespace EscolaAPI.Services.Interfaces
{
    public interface IProfessorService
    {
        Task<IEnumerable<ProfessorDto>> GetAllAsync();
        Task<ProfessorDto?> GetByIdAsync(int id);
        Task<ProfessorDto> CriarAsync(CriarProfessorDto dto);
        Task<bool> DeletarAsync(int id);
        Task VincularTurmaComponenteAsync(int professorId, VincularTurmaComponenteDto dto);
        Task DesvincularTurmaComponenteAsync(int professorId, int turmaId, int componenteId);
    }
}
