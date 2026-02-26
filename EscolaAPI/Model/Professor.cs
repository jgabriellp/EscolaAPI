namespace EscolaAPI.Model
{
    public class Professor
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;

        public int? UsuarioId { get; set; }      // era int, agora int?
        public Usuario? Usuario { get; set; }    // era null!, agora nullable

        public ICollection<ProfessorTurmaComponente> TurmasComponentes { get; set; } = new List<ProfessorTurmaComponente>();
    }
}
