using EscolaAPI.Model;

namespace EscolaAPI.Dtos.ComponenteCurricular
{
    public class ComponenteCurricularDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public int SerieId { get; set; }
    }

    public class CriarComponenteCurricularDto
    {
        public string Nome { get; set; } = string.Empty;
        public AreaConhecimento Area { get; set; }
        public int SerieId { get; set; }
    }

    public class AtualizarComponenteCurricularDto
    {
        public string Nome { get; set; } = string.Empty;
        public AreaConhecimento Area { get; set; }
    }
}
