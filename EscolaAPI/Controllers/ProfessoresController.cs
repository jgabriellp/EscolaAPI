using EscolaAPI.Dtos.Professor;
using EscolaAPI.Helpers;
using EscolaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscolaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProfessoresController : ControllerBase
    {
        private readonly IProfessorService _service;

        public ProfessoresController(IProfessorService service) => _service = service;

        [HttpGet]
        [Authorize(Roles = "Admin,Coordenador")]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> GetById(int id)
        {
            var perfil = User.GetPerfil();
            if (perfil == "Professor" && User.GetVinculoId() != id)
                return Forbid();

            var professor = await _service.GetByIdAsync(id);
            return professor == null ? NotFound() : Ok(professor);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Criar([FromBody] CriarProfessorDto dto)
        {
            var professor = await _service.CriarAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = professor.Id }, professor);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Deletar(int id)
        {
            var deletado = await _service.DeletarAsync(id);
            return deletado ? NoContent() : NotFound();
        }

        [HttpPost("{id}/turmas-componentes")]
        [Authorize(Roles = "Admin,Coordenador")]
        public async Task<IActionResult> VincularTurmaComponente(int id, [FromBody] VincularTurmaComponenteDto dto)
        {
            await _service.VincularTurmaComponenteAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}/turmas-componentes/{turmaId}/{componenteId}")]
        [Authorize(Roles = "Admin,Coordenador")]
        public async Task<IActionResult> DesvincularTurmaComponente(int id, int turmaId, int componenteId)
        {
            await _service.DesvincularTurmaComponenteAsync(id, turmaId, componenteId);
            return NoContent();
        }
    }
}
