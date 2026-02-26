using EscolaAPI.Model;

namespace EscolaAPI.Repositories.Interfaces
{
    public interface ISerieRepository : IRepository<Serie>
    {
        Task<Serie?> GetComDetalhesAsync(int id);
        Task<bool> NomeExisteAsync(string nome);
    }
}
