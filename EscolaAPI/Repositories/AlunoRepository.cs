using EscolaAPI.Data;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Base;
using EscolaAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EscolaAPI.Repositories
{

    public class AlunoRepository : Repository<Aluno>, IAlunoRepository
    {
        public AlunoRepository(AppDbContext context) : base(context) { }

        public override async Task<IEnumerable<Aluno>> GetAllAsync()
            => await _context.Alunos
                .Include(a => a.Turma)
                    .ThenInclude(t => t.Serie)
                .OrderBy(a => a.Nome)
                .ToListAsync();

        public async Task<IEnumerable<Aluno>> GetByTurmaAsync(int turmaId)
            => await _context.Alunos
                .Include(a => a.Turma)
                .Where(a => a.TurmaId == turmaId)
                .OrderBy(a => a.Nome)
                .ToListAsync();

        public async Task<Aluno?> GetComDetalhesAsync(int id)
            => await _context.Alunos
                .Include(a => a.Turma)
                    .ThenInclude(t => t.Serie)
                .Include(a => a.Notas)
                    .ThenInclude(n => n.ComponenteCurricular)
                .Include(a => a.Frequencias)
                .Include(a => a.Relatorios)
                .FirstOrDefaultAsync(a => a.Id == id);

        public async Task<bool> MatriculaExisteAsync(string matricula)
            => await _context.Alunos.AnyAsync(a => a.Matricula == matricula);
    }
}
