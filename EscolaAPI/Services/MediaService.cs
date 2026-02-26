namespace EscolaAPI.Services
{
    public class MediaService
    {
        // Média semestral — média simples das unidades do semestre (3 unidades)
        public decimal CalcularMediaSemestral(IEnumerable<decimal> notas)
        {
            var lista = notas.ToList();
            if (!lista.Any()) return 0;
            return Math.Round(lista.Average(), 2);
        }

        // Média anual — média dos dois semestres
        public decimal CalcularMediaAnual(decimal mediaSemestre1, decimal mediaSemestre2)
            => Math.Round((mediaSemestre1 + mediaSemestre2) / 2, 2);

        // Média final — aplica recuperação se houver
        public decimal CalcularMediaFinal(decimal mediaAnual, decimal? notaRecuperacao)
        {
            if (notaRecuperacao == null) return mediaAnual;
            return Math.Round((mediaAnual + notaRecuperacao.Value) / 2, 2);
        }

        // Frequência percentual
        public decimal CalcularFrequencia(int totalDiasLetivos, int totalFaltas)
        {
            if (totalDiasLetivos == 0) return 0;
            var presencas = totalDiasLetivos - totalFaltas;
            return Math.Round((decimal)presencas / totalDiasLetivos * 100, 2);
        }
    }
}
