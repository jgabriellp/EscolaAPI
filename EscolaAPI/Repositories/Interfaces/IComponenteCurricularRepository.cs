using EscolaAPI.Model;

namespace EscolaAPI.Repositories.Interfaces
{
    public interface IComponenteCurricularRepository : IRepository<ComponenteCurricular>
    {
        Task<IEnumerable<ComponenteCurricular>> GetBySerieAsync(int serieId);
        Task<bool> NomeExisteNaSerieAsync(string nome, int serieId);
    }
}
