using EscolaAPI.Model;

namespace EscolaAPI.Repositories.Interfaces
{
    public interface IFrequenciaRepository : IRepository<Frequencia>
    {
        Task<IEnumerable<Frequencia>> GetByAlunoEAnoAsync(int alunoId, int ano);
        Task<IEnumerable<Frequencia>> GetByAlunoEMesAsync(int alunoId, int ano, int mes);
        Task<IEnumerable<Frequencia>> GetByTurmaEDataAsync(int turmaId, DateOnly data);
        Task<int> ContarFaltasPorAnoAsync(int alunoId, int ano);
        Task<Frequencia?> GetByAlunoEDataAsync(int alunoId, DateOnly data);
    }
}
