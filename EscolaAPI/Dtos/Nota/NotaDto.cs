namespace EscolaAPI.Dtos.Nota
{
    public class NotaDto
    {
        public int Id { get; set; }
        public int AlunoId { get; set; }
        public string AlunoNome { get; set; } = string.Empty;
        public int ComponenteCurricularId { get; set; }
        public string ComponenteNome { get; set; } = string.Empty;
        public int Unidade { get; set; }
        public int Ano { get; set; }
        public decimal Valor { get; set; }
    }

    public class LancarNotaDto
    {
        public int AlunoId { get; set; }
        public int ComponenteCurricularId { get; set; }
        public int Unidade { get; set; }
        public int Ano { get; set; }
        public decimal Valor { get; set; }
    }

    public class BoletimComponenteDto
    {
        public int ComponenteId { get; set; }
        public string ComponenteNome { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public decimal? Unidade1 { get; set; }
        public decimal? Unidade2 { get; set; }
        public decimal? Unidade3 { get; set; }
        public decimal MediaSemestre1 { get; set; }
        public decimal? Unidade4 { get; set; }
        public decimal? Unidade5 { get; set; }
        public decimal? Unidade6 { get; set; }
        public decimal MediaSemestre2 { get; set; }
        public decimal MediaAnual { get; set; }
        public decimal? NotaRecuperacaoFinal { get; set; }
        public decimal MediaFinal { get; set; }
    }

    public class BoletimDto
    {
        public int AlunoId { get; set; }
        public string AlunoNome { get; set; } = string.Empty;
        public string TurmaNome { get; set; } = string.Empty;
        public string SerieNome { get; set; } = string.Empty;
        public int Ano { get; set; }
        public List<BoletimComponenteDto> Componentes { get; set; } = new();
        public int TotalDiasLetivos { get; set; }
        public int TotalFaltas { get; set; }
        public decimal Frequencia { get; set; }
        public string Resultado { get; set; } = string.Empty;
    }
}
