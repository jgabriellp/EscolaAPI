using EscolaAPI.Model;

namespace EscolaAPI.Dtos
{
    public class CriarUsuarioDto
    {
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public PerfilUsuario Perfil { get; set; }

        // Obrigatório se Perfil == Professor
        public int? ProfessorId { get; set; }

        // Obrigatório se Perfil == Aluno
        public int? AlunoId { get; set; }
    }
}
