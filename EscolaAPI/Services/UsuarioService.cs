using EscolaAPI.Dtos.Usuario;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Interfaces;
using EscolaAPI.Services.Interfaces;

namespace EscolaAPI.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepo;

        public UsuarioService(IUsuarioRepository usuarioRepo)
        {
            _usuarioRepo = usuarioRepo;
        }

        public async Task<IEnumerable<UsuarioDto>> GetAllAsync()
        {
            var usuarios = await _usuarioRepo.GetAllComDetalhesAsync();
            return usuarios.Select(MapToDto);
        }

        public async Task<UsuarioDto?> GetByIdAsync(int id)
        {
            var usuario = await _usuarioRepo.GetComDetalhesAsync(id);
            return usuario == null ? null : MapToDto(usuario);
        }

        public async Task<UsuarioDto?> AtualizarAsync(int id, AtualizarUsuarioDto dto)
        {
            var usuario = await _usuarioRepo.GetComDetalhesAsync(id);
            if (usuario == null) return null;

            // Verifica se o novo email já está em uso por outro usuário
            if (await _usuarioRepo.EmailExisteAsync(dto.Email, ignorarId: id))
                throw new InvalidOperationException("Email já está em uso por outro usuário.");

            usuario.Nome = dto.Nome;
            usuario.Email = dto.Email;

            await _usuarioRepo.UpdateAsync(usuario);
            await _usuarioRepo.SaveChangesAsync();

            return MapToDto(usuario);
        }

        public async Task<UsuarioDto?> AlterarStatusAsync(int id, bool ativo)
        {
            var usuario = await _usuarioRepo.GetByIdAsync(id);
            if (usuario == null) return null;

            // Impede desativar o próprio admin seed
            if (usuario.Id == 1 && !ativo)
                throw new InvalidOperationException("Não é possível desativar o administrador principal.");

            usuario.Ativo = ativo;

            await _usuarioRepo.UpdateAsync(usuario);
            await _usuarioRepo.SaveChangesAsync();

            return MapToDto(usuario);
        }

        public async Task ResetarSenhaAsync(int id, ResetarSenhaDto dto)
        {
            var usuario = await _usuarioRepo.GetByIdAsync(id)
                ?? throw new KeyNotFoundException("Usuário não encontrado.");

            usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.NovaSenha);

            await _usuarioRepo.UpdateAsync(usuario);
            await _usuarioRepo.SaveChangesAsync();
        }

        private static UsuarioDto MapToDto(Usuario u) => new()
        {
            Id = u.Id,
            Nome = u.Nome,
            Email = u.Email,
            Perfil = u.Perfil.ToString(),
            Ativo = u.Ativo,
            CriadoEm = u.CriadoEm,
            VinculoId = u.Perfil switch
            {
                PerfilUsuario.Professor => u.Professor?.Id,
                PerfilUsuario.Aluno => u.Aluno?.Id,
                _ => null
            },
            VinculoNome = u.Perfil switch
            {
                PerfilUsuario.Professor => u.Professor?.Nome,
                PerfilUsuario.Aluno => u.Aluno?.Nome,
                _ => null
            }
        };
    }
}
