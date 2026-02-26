using EscolaAPI.Dtos.Turma;
using EscolaAPI.Helpers;
using EscolaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscolaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TurmasController : ControllerBase
    {
        private readonly ITurmaService _service;

        public TurmasController(ITurmaService service) => _service = service;

        [HttpGet]
        [Authorize(Roles = "Admin,Coordenador")]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("ano/{ano}")]
        [Authorize(Roles = "Admin,Coordenador")]
        public async Task<IActionResult> GetByAno(int ano)
            => Ok(await _service.GetByAnoAsync(ano));

        [HttpGet("professor/{professorId}")]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> GetByProfessor(int professorId)
        {
            // Professor só pode ver suas próprias turmas
            var perfil = User.GetPerfil();
            if (perfil == "Professor" && User.GetVinculoId() != professorId)
                return Forbid();

            return Ok(await _service.GetByProfessorAsync(professorId));
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> GetById(int id)
        {
            var turma = await _service.GetByIdAsync(id);
            return turma == null ? NotFound() : Ok(turma);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Criar([FromBody] CriarTurmaDto dto)
        {
            var turma = await _service.CriarAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = turma.Id }, turma);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarTurmaDto dto)
        {
            var turma = await _service.AtualizarAsync(id, dto);
            return turma == null ? NotFound() : Ok(turma);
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
