using EscolaAPI.Dtos.ComponenteCurricular;
using EscolaAPI.Model;

namespace EscolaAPI.Dtos.Serie
{
    public class SerieDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public TipoAvaliacao TipoAvaliacao { get; set; }
        public string TipoAvaliacaoDescricao => TipoAvaliacao == TipoAvaliacao.Notas
            ? "Notas"
            : "Relatório Descritivo";
        public int TotalTurmas { get; set; }
        public List<ComponenteCurricularDto> Componentes { get; set; } = new();
    }

    public class CriarSerieDto
    {
        public string Nome { get; set; } = string.Empty;
        public TipoAvaliacao TipoAvaliacao { get; set; }
    }

    public class AtualizarSerieDto
    {
        public string Nome { get; set; } = string.Empty;
    }
}
