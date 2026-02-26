using EscolaAPI.Dtos.Serie;

namespace EscolaAPI.Services.Interfaces
{
    public interface ISerieService
    {
        Task<IEnumerable<SerieDto>> GetAllAsync();
        Task<SerieDto?> GetByIdAsync(int id);
        Task<SerieDto> CriarAsync(CriarSerieDto dto);
        Task<SerieDto?> AtualizarAsync(int id, AtualizarSerieDto dto);
        Task<bool> DeletarAsync(int id);
    }
}
