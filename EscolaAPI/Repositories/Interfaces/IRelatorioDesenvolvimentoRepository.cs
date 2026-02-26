using EscolaAPI.Model;

namespace EscolaAPI.Repositories.Interfaces
{
    public interface IRelatorioDesenvolvimentoRepository : IRepository<RelatorioDesenvolvimento>
    {
        Task<IEnumerable<RelatorioDesenvolvimento>> GetByAlunoAsync(int alunoId, int ano);
        Task<RelatorioDesenvolvimento?> GetByAlunoEBimestreAsync(int alunoId, int ano, int bimestre);
        Task<IEnumerable<RelatorioDesenvolvimento>> GetByTurmaEBimestreAsync(int turmaId, int ano, int bimestre);
    }
}
