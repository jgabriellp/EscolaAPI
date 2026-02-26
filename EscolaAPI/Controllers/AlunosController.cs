using EscolaAPI.Dtos.Aluno;
using EscolaAPI.Helpers;
using EscolaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscolaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AlunosController : ControllerBase
    {
        private readonly IAlunoService _service;

        public AlunosController(IAlunoService service) => _service = service;

        [HttpGet]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("turma/{turmaId}")]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> GetByTurma(int turmaId)
            => Ok(await _service.GetByTurmaAsync(turmaId));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            // Aluno só pode ver a si mesmo
            var perfil = User.GetPerfil();
            if (perfil == "Aluno" && User.GetVinculoId() != id)
                return Forbid();

            var aluno = await _service.GetByIdAsync(id);
            return aluno == null ? NotFound() : Ok(aluno);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Coordenador")]
        public async Task<IActionResult> Criar([FromBody] CriarAlunoDto dto)
        {
            var aluno = await _service.CriarAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = aluno.Id }, aluno);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Coordenador")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarAlunoDto dto)
        {
            var aluno = await _service.AtualizarAsync(id, dto);
            return aluno == null ? NotFound() : Ok(aluno);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Deletar(int id)
        {
            var deletado = await _service.DeletarAsync(id);
            return deletado ? NoContent() : NotFound();
        }
    }
}
