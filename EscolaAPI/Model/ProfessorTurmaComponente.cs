namespace EscolaAPI.Model
{
    // Tabela de junção: Professor <-> Turma <-> ComponenteCurricular
    // Ex: "Prof. João ensina Matemática na Turma A do 3º Ano"
    public class ProfessorTurmaComponente
    {
        public int Id { get; set; }
        public int ProfessorId { get; set; }
        public Professor Professor { get; set; } = null!;
        public int TurmaId { get; set; }
        public Turma Turma { get; set; } = null!;
        public int? ComponenteCurricularId { get; set; }
        public ComponenteCurricular? ComponenteCurricular { get; set; }
    }
}
