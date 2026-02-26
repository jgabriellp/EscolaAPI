namespace EscolaAPI.Dtos.Aluno
{
    public class AlunoDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public DateTime DataNascimento { get; set; }
        public string? Matricula { get; set; }
        public int TurmaId { get; set; }
        public string TurmaNome { get; set; } = string.Empty;
        public string SerieNome { get; set; } = string.Empty;
    }

    public class CriarAlunoDto
    {
        public string Nome { get; set; } = string.Empty;
        public DateTime DataNascimento { get; set; }
        public string? Matricula { get; set; }
        public int TurmaId { get; set; }
    }

    public class AtualizarAlunoDto
    {
        public string Nome { get; set; } = string.Empty;
        public DateTime DataNascimento { get; set; }
        public string? Matricula { get; set; }
        public int TurmaId { get; set; }
    }
}
