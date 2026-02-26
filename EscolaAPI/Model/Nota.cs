namespace EscolaAPI.Model
{
    public class Nota
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public Aluno Aluno { get; set; } = null!;
        public int ComponenteCurricularId { get; set; }
        public ComponenteCurricular ComponenteCurricular { get; set; } = null!;
        public int Unidade { get; set; }  // 1 a 6
        public int Ano { get; set; }
        public decimal Valor { get; set; }
        public decimal? NotaRecuperacaoFinal { get; set; }
    }
}
