using EscolaAPI.Dtos.Frequencia;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Interfaces;
using EscolaAPI.Services.Interfaces;

namespace EscolaAPI.Services
{
    public class FrequenciaService : IFrequenciaService
    {
        private readonly IFrequenciaRepository _frequenciaRepo;

        public FrequenciaService(IFrequenciaRepository frequenciaRepo)
        {
            _frequenciaRepo = frequenciaRepo;
        }
        public async Task<IEnumerable<FrequenciaDto>> GetByAlunoEAnoAsync(int alunoId, int ano)
        {
            var registros = await _frequenciaRepo.GetByAlunoEAnoAsync(alunoId, ano);
            return registros.Select(MapToDto);
        }

        public async Task<IEnumerable<FrequenciaDto>> GetByAlunoEMesAsync(int alunoId, int ano, int mes)
        {
            var registros = await _frequenciaRepo.GetByAlunoEMesAsync(alunoId, ano, mes);
            return registros.Select(MapToDto);
        }

        public async Task<IEnumerable<FrequenciaDto>> GetByTurmaEDataAsync(int turmaId, DateOnly data)
        {
            var registros = await _frequenciaRepo.GetByTurmaEDataAsync(turmaId, data);
            return registros.Select(MapToDto);
        }

        public async Task<FrequenciaDto> LancarAsync(LancarFrequenciaDto dto)
        {
            // Upsert: atualiza se já existe para aquele dia
            var existente = await _frequenciaRepo.GetByAlunoEDataAsync(dto.AlunoId, dto.Data);

            if (existente != null)
            {
                existente.Presente = dto.Presente;
                await _frequenciaRepo.UpdateAsync(existente);
                await _frequenciaRepo.SaveChangesAsync();
                return MapToDto(existente);
            }

            var frequencia = new Frequencia
            {
                AlunoId = dto.AlunoId,
                Data = dto.Data,
                Presente = dto.Presente
            };

            await _frequenciaRepo.AddAsync(frequencia);
            await _frequenciaRepo.SaveChangesAsync();
            return MapToDto(frequencia);
        }

        public async Task LancarTurmaAsync(LancarFrequenciaTurmaDto dto)
        {
            // Lança presença/falta para a turma inteira de uma vez
            foreach (var (alunoId, presente) in dto.Presencas)
            {
                await LancarAsync(new LancarFrequenciaDto
                {
                    AlunoId = alunoId,
                    Data = dto.Data,
                    Presente = presente
                });
            }
        }

        public async Task<bool> DeletarAsync(int id)
        {
            var frequencia = await _frequenciaRepo.GetByIdAsync(id);
            if (frequencia == null) return false;

            await _frequenciaRepo.DeleteAsync(frequencia);
            await _frequenciaRepo.SaveChangesAsync();
            return true;
        }

        private static FrequenciaDto MapToDto(Frequencia f) => new()
        {
            Id = f.Id,
            AlunoId = f.AlunoId,
            AlunoNome = f.Aluno?.Nome ?? string.Empty,
            Data = f.Data,
            Presente = f.Presente
        };
    }
}
