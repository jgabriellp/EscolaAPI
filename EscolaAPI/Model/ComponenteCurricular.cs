namespace EscolaAPI.Model
{
    public class ComponenteCurricular
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public AreaConhecimento Area { get; set; }
        public int SerieId { get; set; }
        public Serie Serie { get; set; } = null!;
        public ICollection<Nota> Notas { get; set; } = new List<Nota>();
        public ICollection<ProfessorTurmaComponente> ProfessoresTurmas { get; set; } = new List<ProfessorTurmaComponente>();
    }

    public enum AreaConhecimento
    {
        Linguagens,
        Matematica,
        CienciasHumanas,
        CienciasDaNatureza,
        EnsinoReligioso,
        ParteDiversificada
    }
}
