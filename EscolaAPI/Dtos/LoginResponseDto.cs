namespace EscolaAPI.Dtos
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Perfil { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public int? VinculoId { get; set; } // ProfessorId ou AlunoId conforme o perfil
    }
}
