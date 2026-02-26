using EscolaAPI.Dtos.ComponenteCurricular;
using EscolaAPI.Dtos.Serie;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Interfaces;
using EscolaAPI.Services.Interfaces;

namespace EscolaAPI.Services
{
    public class SerieService : ISerieService
    {
        private readonly ISerieRepository _serieRepo;

        public SerieService(ISerieRepository serieRepo)
        {
            _serieRepo = serieRepo;
        }

        public async Task<IEnumerable<SerieDto>> GetAllAsync()
        {
            var series = await _serieRepo.GetAllAsync();
            return series.Select(s => MapToDto(s));
        }

        public async Task<SerieDto?> GetByIdAsync(int id)
        {
            var serie = await _serieRepo.GetComDetalhesAsync(id);
            return serie == null ? null : MapToDto(serie);
        }

        public async Task<SerieDto> CriarAsync(CriarSerieDto dto)
        {
            if (await _serieRepo.NomeExisteAsync(dto.Nome))
                throw new InvalidOperationException($"Já existe uma série com o nome '{dto.Nome}'.");

            var serie = new Serie
            {
                Nome = dto.Nome,
                TipoAvaliacao = dto.TipoAvaliacao
            };

            await _serieRepo.AddAsync(serie);
            await _serieRepo.SaveChangesAsync();

            return MapToDto(serie);
        }

        public async Task<SerieDto?> AtualizarAsync(int id, AtualizarSerieDto dto)
        {
            var serie = await _serieRepo.GetByIdAsync(id);
            if (serie == null) return null;

            // Não permite alterar TipoAvaliacao após criação pois impacta turmas e alunos
            serie.Nome = dto.Nome;

            await _serieRepo.UpdateAsync(serie);
            await _serieRepo.SaveChangesAsync();

            return MapToDto(serie);
        }

        public async Task<bool> DeletarAsync(int id)
        {
            var serie = await _serieRepo.GetComDetalhesAsync(id);
            if (serie == null) return false;

            if (serie.Turmas.Any())
                throw new InvalidOperationException("Não é possível excluir uma série que possui turmas vinculadas.");

            await _serieRepo.DeleteAsync(serie);
            await _serieRepo.SaveChangesAsync();
            return true;
        }

        private static SerieDto MapToDto(Serie s) => new()
        {
            Id = s.Id,
            Nome = s.Nome,
            TipoAvaliacao = s.TipoAvaliacao,
            TotalTurmas = s.Turmas?.Count ?? 0,
            Componentes = s.ComponentesCurriculares?.Select(c => new ComponenteCurricularDto
            {
                Id = c.Id,
                Nome = c.Nome,
                Area = c.Area.ToString(),
                SerieId = c.SerieId
            }).ToList() ?? new()
        };
    }
}
