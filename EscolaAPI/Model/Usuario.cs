namespace EscolaAPI.Model
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SenhaHash { get; set; } = string.Empty;
        public PerfilUsuario Perfil { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

        // Navegação opcional — só preenchida conforme o perfil
        public Professor? Professor { get; set; }
        public Aluno? Aluno { get; set; }
    }

    public enum PerfilUsuario
    {
        Admin,
        Coordenador,
        Professor,
        Aluno
    }
}
