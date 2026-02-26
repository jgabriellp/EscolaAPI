namespace EscolaAPI.Model
{
    public class Aluno
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public DateTime DataNascimento { get; set; }
        public string? Matricula { get; set; }
        public int TurmaId { get; set; }
        public Turma Turma { get; set; } = null!;

        public int? UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public ICollection<Nota> Notas { get; set; } = new List<Nota>();
        public ICollection<Frequencia> Frequencias { get; set; } = new List<Frequencia>();
        public ICollection<RelatorioDesenvolvimento> Relatorios { get; set; } = new List<RelatorioDesenvolvimento>();
    }
}
