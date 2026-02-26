using EscolaAPI.Data;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Base;
using EscolaAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EscolaAPI.Repositories
{

    public class FrequenciaRepository : Repository<Frequencia>, IFrequenciaRepository
    {
        public FrequenciaRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Frequencia>> GetByAlunoEAnoAsync(int alunoId, int ano)
            => await _context.Frequencias
                .Where(f => f.AlunoId == alunoId && f.Data.Year == ano)
                .OrderBy(f => f.Data)
                .ToListAsync();

        public async Task<IEnumerable<Frequencia>> GetByAlunoEMesAsync(int alunoId, int ano, int mes)
            => await _context.Frequencias
                .Where(f => f.AlunoId == alunoId
                         && f.Data.Year == ano
                         && f.Data.Month == mes)
                .OrderBy(f => f.Data)
                .ToListAsync();

        public async Task<IEnumerable<Frequencia>> GetByTurmaEDataAsync(int turmaId, DateOnly data)
            => await _context.Frequencias
                .Include(f => f.Aluno)
                .Where(f => f.Aluno.TurmaId == turmaId && f.Data == data)
                .OrderBy(f => f.Aluno.Nome)
                .ToListAsync();

        public async Task<int> ContarFaltasPorAnoAsync(int alunoId, int ano)
            => await _context.Frequencias
                .CountAsync(f => f.AlunoId == alunoId
                              && f.Data.Year == ano
                              && !f.Presente);

        public async Task<Frequencia?> GetByAlunoEDataAsync(int alunoId, DateOnly data)
            => await _context.Frequencias
                .FirstOrDefaultAsync(f => f.AlunoId == alunoId && f.Data == data);
    }
}
