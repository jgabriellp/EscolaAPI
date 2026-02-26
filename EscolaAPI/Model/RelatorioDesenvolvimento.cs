namespace EscolaAPI.Model
{
    // Usado apenas para Maternal / Pré-escola
    public class RelatorioDesenvolvimento
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public Aluno Aluno { get; set; } = null!;
        public int Ano { get; set; }
        public int Bimestre { get; set; }  // 1, 2, 3 ou 4
        public string Descricao { get; set; } = string.Empty;
    }
}
