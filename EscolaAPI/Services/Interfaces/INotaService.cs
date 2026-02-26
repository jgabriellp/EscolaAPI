using EscolaAPI.Dtos.Nota;

namespace EscolaAPI.Services.Interfaces
{
    public interface INotaService
    {
        Task<NotaDto> LancarOuAtualizarAsync(LancarNotaDto dto);
        Task<IEnumerable<NotaDto>> GetByTurmaEComponenteAsync(int turmaId, int componenteId, int ano);
        Task<BoletimDto> GetBoletimAsync(int alunoId, int ano);
        Task<bool> DeletarAsync(int id);
    }
}
