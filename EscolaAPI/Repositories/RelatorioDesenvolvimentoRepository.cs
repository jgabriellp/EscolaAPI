using EscolaAPI.Data;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Base;
using EscolaAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EscolaAPI.Repositories
{
    public class RelatorioDesenvolvimentoRepository : Repository<RelatorioDesenvolvimento>, IRelatorioDesenvolvimentoRepository
    {
        public RelatorioDesenvolvimentoRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<RelatorioDesenvolvimento>> GetByAlunoAsync(int alunoId, int ano)
            => await _context.RelatoriosDesenvolvimento
                .Where(r => r.AlunoId == alunoId && r.Ano == ano)
                .OrderBy(r => r.Bimestre)
                .ToListAsync();

        public async Task<RelatorioDesenvolvimento?> GetByAlunoEBimestreAsync(int alunoId, int ano, int bimestre)
            => await _context.RelatoriosDesenvolvimento
                .FirstOrDefaultAsync(r => r.AlunoId == alunoId
                                       && r.Ano == ano
                                       && r.Bimestre == bimestre);

        public async Task<IEnumerable<RelatorioDesenvolvimento>> GetByTurmaEBimestreAsync(int turmaId, int ano, int bimestre)
            => await _context.RelatoriosDesenvolvimento
                .Include(r => r.Aluno)
                .Where(r => r.Aluno.TurmaId == turmaId
                         && r.Ano == ano
                         && r.Bimestre == bimestre)
                .OrderBy(r => r.Aluno.Nome)
                .ToListAsync();
    }
}
