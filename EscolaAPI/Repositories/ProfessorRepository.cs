using EscolaAPI.Data;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Base;
using EscolaAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EscolaAPI.Repositories
{
    public class ProfessorRepository : Repository<Professor>, IProfessorRepository
    {
        public ProfessorRepository(AppDbContext context) : base(context) { }

        public override async Task<IEnumerable<Professor>> GetAllAsync()
           => await _context.Professores
               .Include(p => p.TurmasComponentes)
                   .ThenInclude(tc => tc.Turma)
                       .ThenInclude(t => t.Serie)
               .Include(p => p.TurmasComponentes)
                   .ThenInclude(tc => tc.ComponenteCurricular)
               .OrderBy(p => p.Nome)
               .ToListAsync();

        public async Task<Professor?> GetComDetalhesAsync(int id)
            => await _context.Professores
                .Include(p => p.TurmasComponentes)
                    .ThenInclude(tc => tc.Turma)
                        .ThenInclude(t => t.Serie)
                .Include(p => p.TurmasComponentes)
                    .ThenInclude(tc => tc.ComponenteCurricular)
                .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<IEnumerable<Professor>> GetByTurmaAsync(int turmaId)
            => await _context.ProfessorTurmaComponentes
                .Where(p => p.TurmaId == turmaId)
                .Select(p => p.Professor)
                .Distinct()
                .ToListAsync();

        public async Task<bool> TemAcessoATurmaAsync(int professorId, int turmaId)
            => await _context.ProfessorTurmaComponentes
                .AnyAsync(p => p.ProfessorId == professorId && p.TurmaId == turmaId);

        public async Task<bool> TemAcessoAComponenteAsync(int professorId, int turmaId, int componenteId)
            => await _context.ProfessorTurmaComponentes
                .AnyAsync(p => p.ProfessorId == professorId
                            && p.TurmaId == turmaId
                            && p.ComponenteCurricularId == componenteId);
    }
}
