using EscolaAPI.Dtos.Frequencia;

namespace EscolaAPI.Services.Interfaces
{
    public interface IFrequenciaService
    {
        Task<IEnumerable<FrequenciaDto>> GetByAlunoEAnoAsync(int alunoId, int ano);
        Task<IEnumerable<FrequenciaDto>> GetByAlunoEMesAsync(int alunoId, int ano, int mes);
        Task<IEnumerable<FrequenciaDto>> GetByTurmaEDataAsync(int turmaId, DateOnly data);
        Task<FrequenciaDto> LancarAsync(LancarFrequenciaDto dto);
        Task LancarTurmaAsync(LancarFrequenciaTurmaDto dto);
        Task<bool> DeletarAsync(int id);
    }
}
