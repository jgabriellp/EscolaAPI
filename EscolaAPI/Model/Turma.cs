namespace EscolaAPI.Model
{
    public class Turma
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty; // "Turma A", "Turma B"
        public int Ano { get; set; }
        public int SerieId { get; set; }
        public Serie Serie { get; set; } = null!;
        public ICollection<Aluno> Alunos { get; set; } = new List<Aluno>();
        public ICollection<ProfessorTurmaComponente> ProfessoresComponentes { get; set; } = new List<ProfessorTurmaComponente>();
    }
}
