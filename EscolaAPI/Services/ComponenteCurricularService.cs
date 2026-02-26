using EscolaAPI.Dtos.ComponenteCurricular;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Interfaces;
using EscolaAPI.Services.Interfaces;

namespace EscolaAPI.Services
{
    public class ComponenteCurricularService : IComponenteCurricularService
    {
        private readonly IComponenteCurricularRepository _componenteRepo;
        private readonly ISerieRepository _serieRepo;

        public ComponenteCurricularService(
            IComponenteCurricularRepository componenteRepo,
            ISerieRepository serieRepo)
        {
            _componenteRepo = componenteRepo;
            _serieRepo = serieRepo;
        }

        public async Task<IEnumerable<ComponenteCurricularDto>> GetBySerieAsync(int serieId)
        {
            var componentes = await _componenteRepo.GetBySerieAsync(serieId);
            return componentes.Select(MapToDto);
        }

        public async Task<ComponenteCurricularDto?> GetByIdAsync(int id)
        {
            var componente = await _componenteRepo.GetByIdAsync(id);
            return componente == null ? null : MapToDto(componente);
        }

        public async Task<ComponenteCurricularDto> CriarAsync(CriarComponenteCurricularDto dto)
        {
            var serie = await _serieRepo.GetByIdAsync(dto.SerieId)
                ?? throw new KeyNotFoundException("Série não encontrada.");

            // Bloqueia criação de componente em série do tipo RelatorioDescritivo
            if (serie.TipoAvaliacao == TipoAvaliacao.RelatorioDescritivo)
                throw new InvalidOperationException(
                    "Séries com avaliação descritiva (ex: Maternal) não possuem componentes curriculares.");

            if (await _componenteRepo.NomeExisteNaSerieAsync(dto.Nome, dto.SerieId))
                throw new InvalidOperationException(
                    $"Já existe um componente '{dto.Nome}' nessa série.");

            var componente = new ComponenteCurricular
            {
                Nome = dto.Nome,
                Area = dto.Area,
                SerieId = dto.SerieId
            };

            await _componenteRepo.AddAsync(componente);
            await _componenteRepo.SaveChangesAsync();

            return MapToDto(componente);
        }

        public async Task<ComponenteCurricularDto?> AtualizarAsync(int id, AtualizarComponenteCurricularDto dto)
        {
            var componente = await _componenteRepo.GetByIdAsync(id);
            if (componente == null) return null;

            componente.Nome = dto.Nome;
            componente.Area = dto.Area;

            await _componenteRepo.UpdateAsync(componente);
            await _componenteRepo.SaveChangesAsync();

            return MapToDto(componente);
        }

        public async Task<bool> DeletarAsync(int id)
        {
            var componente = await _componenteRepo.GetByIdAsync(id);
            if (componente == null) return false;

            await _componenteRepo.DeleteAsync(componente);
            await _componenteRepo.SaveChangesAsync();
            return true;
        }

        private static ComponenteCurricularDto MapToDto(ComponenteCurricular c) => new()
        {
            Id = c.Id,
            Nome = c.Nome,
            Area = c.Area.ToString(),
            SerieId = c.SerieId
        };
    }
}
