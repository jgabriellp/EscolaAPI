using EscolaAPI.Dtos.Usuario;

namespace EscolaAPI.Services.Interfaces
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioDto>> GetAllAsync();
        Task<UsuarioDto?> GetByIdAsync(int id);
        Task<UsuarioDto?> AtualizarAsync(int id, AtualizarUsuarioDto dto);
        Task<UsuarioDto?> AlterarStatusAsync(int id, bool ativo);
        Task ResetarSenhaAsync(int id, ResetarSenhaDto dto);
    }
}
