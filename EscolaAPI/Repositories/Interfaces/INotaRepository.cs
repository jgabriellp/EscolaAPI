using EscolaAPI.Model;

namespace EscolaAPI.Repositories.Interfaces
{
    public interface INotaRepository : IRepository<Nota>
    {
        Task<IEnumerable<Nota>> GetByAlunoAsync(int alunoId, int ano);
        Task<IEnumerable<Nota>> GetByTurmaEComponenteAsync(int turmaId, int componenteId, int ano);
        Task<Nota?> GetByAlunoComponenteUnidadeAsync(int alunoId, int componenteId, int unidade, int ano);
    }
}
