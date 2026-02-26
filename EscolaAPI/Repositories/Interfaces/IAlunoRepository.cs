using EscolaAPI.Model;

namespace EscolaAPI.Repositories.Interfaces
{
    public interface IAlunoRepository : IRepository<Aluno>
    {
        Task<IEnumerable<Aluno>> GetByTurmaAsync(int turmaId);
        Task<Aluno?> GetComDetalhesAsync(int id);
        Task<bool> MatriculaExisteAsync(string matricula);
    }
}
