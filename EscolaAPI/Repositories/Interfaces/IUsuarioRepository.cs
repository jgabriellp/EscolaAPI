using EscolaAPI.Model;

namespace EscolaAPI.Repositories.Interfaces
{
    public interface IUsuarioRepository : IRepository<Usuario>
    {
        Task<IEnumerable<Usuario>> GetAllComDetalhesAsync();
        Task<Usuario?> GetComDetalhesAsync(int id);
        Task<bool> EmailExisteAsync(string email, int? ignorarId = null);
    }
}
