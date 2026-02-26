namespace EscolaAPI.Controllers
{
    using EscolaAPI.Data;
    using EscolaAPI.Dtos;
    using EscolaAPI.Helpers;
    using EscolaAPI.Model;
    using EscolaAPI.Services;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.EntityFrameworkCore;
    using System.Security.Claims;

    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly TokenService _tokenService;

        public AuthController(AppDbContext context, TokenService tokenService)
        {
            _context = context;
            _tokenService = tokenService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Professor)
                .Include(u => u.Aluno)
                .FirstOrDefaultAsync(u => u.Email == dto.Email && u.Ativo);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.SenhaHash))
                return Unauthorized(new { message = "Email ou senha inválidos." });

            var vinculoId = usuario.Perfil switch
            {
                PerfilUsuario.Professor => usuario.Professor?.Id,
                PerfilUsuario.Aluno => usuario.Aluno?.Id,
                _ => null
            };

            var token = _tokenService.GerarToken(usuario, vinculoId);

            return Ok(new LoginResponseDto
            {
                Token = token,
                Nome = usuario.Nome,
                Perfil = usuario.Perfil.ToString(),
                UsuarioId = usuario.Id,
                VinculoId = vinculoId
            });
        }

        [HttpPost("criar-usuario")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CriarUsuario([FromBody] CriarUsuarioDto dto)
        {
            if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Email))
                return BadRequest(new { message = "Email já cadastrado." });

            var usuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email,
                SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
                Perfil = dto.Perfil
            };

            if (dto.Perfil == PerfilUsuario.Professor && dto.ProfessorId.HasValue)
            {
                var professor = await _context.Professores.FindAsync(dto.ProfessorId);
                if (professor == null)
                    return BadRequest(new { message = "Professor não encontrado." });
                usuario.Professor = professor;
            }

            if (dto.Perfil == PerfilUsuario.Aluno && dto.AlunoId.HasValue)
            {
                var aluno = await _context.Alunos.FindAsync(dto.AlunoId);
                if (aluno == null)
                    return BadRequest(new { message = "Aluno não encontrado." });
                usuario.Aluno = aluno;
            }

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Usuário criado com sucesso.", id = usuario.Id });
        }

        [HttpPost("alterar-senha")]
        [Authorize]
        public async Task<IActionResult> AlterarSenha([FromBody] AlterarSenhaDto dto)
        {
            var usuarioId = User.GetUsuarioId();
            var usuario = await _context.Usuarios.FindAsync(usuarioId);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.SenhaAtual, usuario.SenhaHash))
                return BadRequest(new { message = "Senha atual incorreta." });

            usuario.SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.NovaSenha);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Senha alterada com sucesso." });
        }
    }
}
