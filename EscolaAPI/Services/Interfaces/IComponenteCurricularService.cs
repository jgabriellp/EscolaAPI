using EscolaAPI.Dtos.ComponenteCurricular;

namespace EscolaAPI.Services.Interfaces
{
    public interface IComponenteCurricularService
    {
        Task<IEnumerable<ComponenteCurricularDto>> GetBySerieAsync(int serieId);
        Task<ComponenteCurricularDto?> GetByIdAsync(int id);
        Task<ComponenteCurricularDto> CriarAsync(CriarComponenteCurricularDto dto);
        Task<ComponenteCurricularDto?> AtualizarAsync(int id, AtualizarComponenteCurricularDto dto);
        Task<bool> DeletarAsync(int id);
    }
}
