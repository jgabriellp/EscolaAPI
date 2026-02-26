using EscolaAPI.Model;

namespace EscolaAPI.Repositories.Interfaces
{
    public interface ITurmaRepository : IRepository<Turma>
    {
        Task<IEnumerable<Turma>> GetBySerieAsync(int serieId);
        Task<IEnumerable<Turma>> GetByAnoAsync(int ano);
        Task<Turma?> GetComAlunosAsync(int id);
        Task<IEnumerable<Turma>> GetByProfessorAsync(int professorId);
    }
}
