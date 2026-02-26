using EscolaAPI.Data;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Base;
using EscolaAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EscolaAPI.Repositories
{
    public class SerieRepository : Repository<Serie>, ISerieRepository
    {
        public SerieRepository(AppDbContext context) : base(context) { }

        public async Task<Serie?> GetComDetalhesAsync(int id)
            => await _context.Series
                .Include(s => s.Turmas)
                .Include(s => s.ComponentesCurriculares)
                .FirstOrDefaultAsync(s => s.Id == id);

        public async Task<bool> NomeExisteAsync(string nome)
            => await _context.Series.AnyAsync(s => s.Nome.ToLower() == nome.ToLower());
    }
}
