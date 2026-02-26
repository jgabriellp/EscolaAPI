using EscolaAPI.Data;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Base;
using EscolaAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EscolaAPI.Repositories
{
    public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Usuario>> GetAllComDetalhesAsync()
            => await _context.Usuarios
                .Include(u => u.Professor)
                .Include(u => u.Aluno)
                .OrderBy(u => u.Nome)
                .ToListAsync();

        public async Task<Usuario?> GetComDetalhesAsync(int id)
            => await _context.Usuarios
                .Include(u => u.Professor)
                .Include(u => u.Aluno)
                .FirstOrDefaultAsync(u => u.Id == id);

        public async Task<bool> EmailExisteAsync(string email, int? ignorarId = null)
            => await _context.Usuarios
                .AnyAsync(u => u.Email.ToLower() == email.ToLower()
                            && (ignorarId == null || u.Id != ignorarId));
    }
}
