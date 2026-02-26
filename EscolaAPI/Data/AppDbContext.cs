using EscolaAPI.Model;
using Microsoft.EntityFrameworkCore;

namespace EscolaAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Professor> Professores { get; set; }
        public DbSet<ProfessorTurmaComponente> ProfessorTurmaComponentes { get; set; }
        public DbSet<Serie> Series { get; set; }
        public DbSet<Turma> Turmas { get; set; }
        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<ComponenteCurricular> ComponentesCurriculares { get; set; }
        public DbSet<Nota> Notas { get; set; }
        public DbSet<Frequencia> Frequencias { get; set; }
        public DbSet<RelatorioDesenvolvimento> RelatoriosDesenvolvimento { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<ProfessorTurmaComponente>()
                .HasIndex(p => new { p.ProfessorId, p.TurmaId, p.ComponenteCurricularId })
                .IsUnique();

            modelBuilder.Entity<Nota>()
                .HasIndex(n => new { n.AlunoId, n.ComponenteCurricularId, n.Unidade, n.Ano })
                .IsUnique();

            modelBuilder.Entity<Frequencia>()
                .HasIndex(f => new { f.AlunoId, f.Data })
                .IsUnique();

            modelBuilder.Entity<Aluno>()
                .HasOne(a => a.Usuario)
                .WithOne(u => u.Aluno)
                .HasForeignKey<Aluno>(a => a.UsuarioId)
                .IsRequired(false);

            // Apenas o admin inicial permanece no seed
            modelBuilder.Entity<Usuario>().HasData(new Usuario
            {
                Id = 1,
                Nome = "Administrador",
                Email = "admin@escola.com",
                SenhaHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Perfil = PerfilUsuario.Admin,
                Ativo = true,
                CriadoEm = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            });
        }
    }
}
