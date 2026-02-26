namespace EscolaAPI.Model
{
    public class Serie
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty; // "Maternal", "1º Ano", "3º Ano"...
        public TipoAvaliacao TipoAvaliacao { get; set; }
        public ICollection<Turma> Turmas { get; set; } = new List<Turma>();
        public ICollection<ComponenteCurricular> ComponentesCurriculares { get; set; } = new List<ComponenteCurricular>();
    }

    public enum TipoAvaliacao
    {
        Notas,
        RelatorioDescritivo
    }
}
