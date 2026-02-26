using EscolaAPI.Data;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Base;
using EscolaAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EscolaAPI.Repositories
{

    public class TurmaRepository : Repository<Turma>, ITurmaRepository
    {
        public TurmaRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Turma>> GetBySerieAsync(int serieId)
            => await _context.Turmas
                .Include(t => t.Serie)
                .Where(t => t.SerieId == serieId)
                .ToListAsync();

        public async Task<IEnumerable<Turma>> GetByAnoAsync(int ano)
            => await _context.Turmas
                .Include(t => t.Serie)
                .Include(t => t.Alunos)
                .Where(t => t.Ano == ano)
                .ToListAsync();

        public async Task<Turma?> GetComAlunosAsync(int id)
            => await _context.Turmas
                .Include(t => t.Serie)
                .Include(t => t.Alunos)
                .FirstOrDefaultAsync(t => t.Id == id);

        public async Task<IEnumerable<Turma>> GetByProfessorAsync(int professorId)
        {
            var turmaIds = await _context.ProfessorTurmaComponentes
                .Where(p => p.ProfessorId == professorId)
                .Select(p => p.TurmaId)
                .Distinct()
                .ToListAsync();

            return await _context.Turmas
                .Include(t => t.Serie)
                .Where(t => turmaIds.Contains(t.Id))
                .ToListAsync();
        }
    }
}
