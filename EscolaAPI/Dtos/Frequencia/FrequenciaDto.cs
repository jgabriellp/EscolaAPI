namespace EscolaAPI.Dtos.Frequencia
{
    public class FrequenciaDto
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public string AlunoNome { get; set; } = string.Empty;
        public DateOnly Data { get; set; }
        public bool Presente { get; set; }
    }

    public class LancarFrequenciaDto
    {
        public int AlunoId { get; set; }
        public DateOnly Data { get; set; }
        public bool Presente { get; set; }
    }

    public class LancarFrequenciaTurmaDto
    {
        public int TurmaId { get; set; }
        public DateOnly Data { get; set; }

        // Key: AlunoId, Value: Presente
        public Dictionary<int, bool> Presencas { get; set; } = new();
    }
}
