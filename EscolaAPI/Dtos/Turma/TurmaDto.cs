using EscolaAPI.Model;

namespace EscolaAPI.Dtos.Turma
{
    public class TurmaDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Ano { get; set; }
        public int SerieId { get; set; }
        public string SerieNome { get; set; } = string.Empty;
        public TipoAvaliacao TipoAvaliacao { get; set; }
        public int TotalAlunos { get; set; }
    }

    public class CriarTurmaDto
    {
        public string Nome { get; set; } = string.Empty;
        public int Ano { get; set; }
        public int SerieId { get; set; }
    }

    public class AtualizarTurmaDto
    {
        public string Nome { get; set; } = string.Empty;
        public int Ano { get; set; }
        public int SerieId { get; set; }
    }
}
