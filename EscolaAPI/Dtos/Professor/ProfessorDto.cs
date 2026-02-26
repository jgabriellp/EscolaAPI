namespace EscolaAPI.Dtos.Professor
{
    public class ProfessorDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public List<TurmaComponenteDto> TurmasComponentes { get; set; } = new();
    }

    public class TurmaComponenteDto
    {
        public int TurmaId { get; set; }
        public string TurmaNome { get; set; } = string.Empty;
        public string SerieNome { get; set; } = string.Empty;
        public int? ComponenteId { get; set; }
        public string ComponenteNome { get; set; } = string.Empty;
    }

    public class CriarProfessorDto
    {
        public string Nome { get; set; } = string.Empty;
    }

    public class VincularTurmaComponenteDto
    {
        public int TurmaId { get; set; }
        public int? ComponenteCurricularId { get; set; }
    }
}
