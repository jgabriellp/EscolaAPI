namespace EscolaAPI.Dtos.Relatorio
{
    public class RelatorioDesenvolvimentoDto
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public string AlunoNome { get; set; } = string.Empty;
        public int Ano { get; set; }
        public int Bimestre { get; set; }
        public string Descricao { get; set; } = string.Empty;
    }

    public class SalvarRelatorioDto
    {
        public int AlunoId { get; set; }
        public int Ano { get; set; }
        public int Bimestre { get; set; }
        public string Descricao { get; set; } = string.Empty;
    }
}
