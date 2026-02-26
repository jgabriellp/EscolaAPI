using EscolaAPI.Model;

namespace EscolaAPI.Repositories.Interfaces
{
    public interface IProfessorRepository : IRepository<Professor>
    {
        Task<Professor?> GetComDetalhesAsync(int id);
        Task<IEnumerable<Professor>> GetByTurmaAsync(int turmaId);
        Task<bool> TemAcessoATurmaAsync(int professorId, int turmaId);
        Task<bool> TemAcessoAComponenteAsync(int professorId, int turmaId, int componenteId);
    }
}
