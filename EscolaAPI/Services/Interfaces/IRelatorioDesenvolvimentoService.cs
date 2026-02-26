using EscolaAPI.Dtos.Relatorio;

namespace EscolaAPI.Services.Interfaces
{
    public interface IRelatorioDesenvolvimentoService
    {
        Task<IEnumerable<RelatorioDesenvolvimentoDto>> GetByAlunoAsync(int alunoId, int ano);
        Task<RelatorioDesenvolvimentoDto?> GetByAlunoEBimestreAsync(int alunoId, int ano, int bimestre);
        Task<IEnumerable<RelatorioDesenvolvimentoDto>> GetByTurmaEBimestreAsync(int turmaId, int ano, int bimestre);
        Task<RelatorioDesenvolvimentoDto> SalvarAsync(SalvarRelatorioDto dto);
        Task<bool> DeletarAsync(int id);
    }
}
