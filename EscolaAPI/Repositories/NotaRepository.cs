using EscolaAPI.Data;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Base;
using EscolaAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EscolaAPI.Repositories
{

    public class NotaRepository : Repository<Nota>, INotaRepository
    {
        public NotaRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Nota>> GetByAlunoAsync(int alunoId, int ano)
            => await _context.Notas
                .Include(n => n.ComponenteCurricular)
                .Where(n => n.AlunoId == alunoId && n.Ano == ano)
                .ToListAsync();

        public async Task<IEnumerable<Nota>> GetByTurmaEComponenteAsync(int turmaId, int componenteId, int ano)
            => await _context.Notas
                .Include(n => n.Aluno)
                .Where(n => n.Aluno.TurmaId == turmaId
                         && n.ComponenteCurricularId == componenteId
                         && n.Ano == ano)
                .OrderBy(n => n.Aluno.Nome)
                .ToListAsync();

        public async Task<Nota?> GetByAlunoComponenteUnidadeAsync(int alunoId, int componenteId, int unidade, int ano)
            => await _context.Notas
                .FirstOrDefaultAsync(n => n.AlunoId == alunoId
                                       && n.ComponenteCurricularId == componenteId
                                       && n.Unidade == unidade
                                       && n.Ano == ano);
    }
}
