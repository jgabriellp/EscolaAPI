namespace EscolaAPI.Model
{
    public class Frequencia
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public Aluno Aluno { get; set; } = null!;
        public DateOnly Data { get; set; }
        public bool Presente { get; set; }
    }
}
