using EscolaAPI.Data;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Base;
using EscolaAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EscolaAPI.Repositories
{
    public class ComponenteCurricularRepository : Repository<ComponenteCurricular>, IComponenteCurricularRepository
    {
        public ComponenteCurricularRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<ComponenteCurricular>> GetBySerieAsync(int serieId)
            => await _context.ComponentesCurriculares
                .Where(c => c.SerieId == serieId)
                .OrderBy(c => c.Nome)
                .ToListAsync();

        public async Task<bool> NomeExisteNaSerieAsync(string nome, int serieId)
            => await _context.ComponentesCurriculares
                .AnyAsync(c => c.Nome.ToLower() == nome.ToLower() && c.SerieId == serieId);
    }
}
