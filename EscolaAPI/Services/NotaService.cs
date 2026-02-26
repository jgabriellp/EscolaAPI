using EscolaAPI.Dtos.Nota;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Interfaces;
using EscolaAPI.Services.Interfaces;

namespace EscolaAPI.Services
{
    public class NotaService : INotaService
    {
        private readonly INotaRepository _notaRepo;
        private readonly IAlunoRepository _alunoRepo;
        private readonly MediaService _mediaService;

        public NotaService(INotaRepository notaRepo, IAlunoRepository alunoRepo, MediaService mediaService)
        {
            _notaRepo = notaRepo;
            _alunoRepo = alunoRepo;
            _mediaService = mediaService;
        }

        public async Task<NotaDto> LancarOuAtualizarAsync(LancarNotaDto dto)
        {
            if (dto.Unidade < 1 || dto.Unidade > 6)
                throw new ArgumentException("Unidade deve ser entre 1 e 6.");

            if (dto.Valor < 0 || dto.Valor > 10)
                throw new ArgumentException("Nota deve ser entre 0 e 10.");

            // Upsert: atualiza se já existe, cria se não existe
            var nota = await _notaRepo.GetByAlunoComponenteUnidadeAsync(
                dto.AlunoId, dto.ComponenteCurricularId, dto.Unidade, dto.Ano);

            if (nota != null)
            {
                nota.Valor = dto.Valor;
                await _notaRepo.UpdateAsync(nota);
            }
            else
            {
                nota = new Nota
                {
                    AlunoId = dto.AlunoId,
                    ComponenteCurricularId = dto.ComponenteCurricularId,
                    Unidade = dto.Unidade,
                    Ano = dto.Ano,
                    Valor = dto.Valor
                };
                await _notaRepo.AddAsync(nota);
            }

            await _notaRepo.SaveChangesAsync();

            return new NotaDto
            {
                Id = nota.Id,
                AlunoId = nota.AlunoId,
                ComponenteCurricularId = nota.ComponenteCurricularId,
                Unidade = nota.Unidade,
                Ano = nota.Ano,
                Valor = nota.Valor
            };
        }

        public async Task<IEnumerable<NotaDto>> GetByTurmaEComponenteAsync(int turmaId, int componenteId, int ano)
        {
            var notas = await _notaRepo.GetByTurmaEComponenteAsync(turmaId, componenteId, ano);
            return notas.Select(n => new NotaDto
            {
                Id = n.Id,
                AlunoId = n.AlunoId,
                AlunoNome = n.Aluno?.Nome ?? string.Empty,
                ComponenteCurricularId = n.ComponenteCurricularId,
                ComponenteNome = n.ComponenteCurricular?.Nome ?? string.Empty,
                Unidade = n.Unidade,
                Ano = n.Ano,
                Valor = n.Valor
            });
        }

        public async Task<BoletimDto> GetBoletimAsync(int alunoId, int ano)
        {
            var aluno = await _alunoRepo.GetComDetalhesAsync(alunoId)
                ?? throw new KeyNotFoundException("Aluno não encontrado.");

            var notas = await _notaRepo.GetByAlunoAsync(alunoId, ano);
            var totalFaltas = aluno.Frequencias.Count(f => f.Data.Year == ano && !f.Presente);

            // Agrupa notas por componente e monta o boletim
            var componentes = notas
                .GroupBy(n => n.ComponenteCurricular)
                .Select(g =>
                {
                    var comp = g.Key!;
                    var u1 = g.FirstOrDefault(n => n.Unidade == 1)?.Valor;
                    var u2 = g.FirstOrDefault(n => n.Unidade == 2)?.Valor;
                    var u3 = g.FirstOrDefault(n => n.Unidade == 3)?.Valor;
                    var u4 = g.FirstOrDefault(n => n.Unidade == 4)?.Valor;
                    var u5 = g.FirstOrDefault(n => n.Unidade == 5)?.Valor;
                    var u6 = g.FirstOrDefault(n => n.Unidade == 6)?.Valor;
                    var recFinal = g.FirstOrDefault()?.NotaRecuperacaoFinal;

                    var s1 = _mediaService.CalcularMediaSemestral(
                        new[] { u1, u2, u3 }.Where(v => v.HasValue).Select(v => v!.Value));
                    var s2 = _mediaService.CalcularMediaSemestral(
                        new[] { u4, u5, u6 }.Where(v => v.HasValue).Select(v => v!.Value));
                    var anual = _mediaService.CalcularMediaAnual(s1, s2);
                    var final = _mediaService.CalcularMediaFinal(anual, recFinal);

                    return new BoletimComponenteDto
                    {
                        ComponenteId = comp.Id,
                        ComponenteNome = comp.Nome,
                        Area = comp.Area.ToString(),
                        Unidade1 = u1,
                        Unidade2 = u2,
                        Unidade3 = u3,
                        MediaSemestre1 = s1,
                        Unidade4 = u4,
                        Unidade5 = u5,
                        Unidade6 = u6,
                        MediaSemestre2 = s2,
                        MediaAnual = anual,
                        NotaRecuperacaoFinal = recFinal,
                        MediaFinal = final
                    };
                }).ToList();

            // Aprovado se média final >= 5 em todos os componentes e frequência >= 75%
            const int totalDiasLetivos = 200;
            var frequencia = _mediaService.CalcularFrequencia(totalDiasLetivos, totalFaltas);
            var aprovado = componentes.All(c => c.MediaFinal >= 5) && frequencia >= 75;

            return new BoletimDto
            {
                AlunoId = aluno.Id,
                AlunoNome = aluno.Nome,
                TurmaNome = aluno.Turma?.Nome ?? string.Empty,
                SerieNome = aluno.Turma?.Serie?.Nome ?? string.Empty,
                Ano = ano,
                Componentes = componentes,
                TotalDiasLetivos = totalDiasLetivos,
                TotalFaltas = totalFaltas,
                Frequencia = frequencia,
                Resultado = aprovado ? "Aprovado" : "Reprovado"
            };
        }

        public async Task<bool> DeletarAsync(int id)
        {
            var nota = await _notaRepo.GetByIdAsync(id);
            if (nota == null) return false;

            await _notaRepo.DeleteAsync(nota);
            await _notaRepo.SaveChangesAsync();
            return true;
        }
    }
}
