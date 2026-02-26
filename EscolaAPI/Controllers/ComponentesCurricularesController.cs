using EscolaAPI.Dtos.ComponenteCurricular;
using EscolaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscolaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ComponentesCurricularesController : ControllerBase
    {
        private readonly IComponenteCurricularService _service;

        public ComponentesCurricularesController(IComponenteCurricularService service)
            => _service = service;

        [HttpGet("serie/{serieId}")]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> GetBySerie(int serieId)
            => Ok(await _service.GetBySerieAsync(serieId));

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> GetById(int id)
        {
            var componente = await _service.GetByIdAsync(id);
            return componente == null ? NotFound() : Ok(componente);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Criar([FromBody] CriarComponenteCurricularDto dto)
        {
            var componente = await _service.CriarAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = componente.Id }, componente);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarComponenteCurricularDto dto)
        {
            var componente = await _service.AtualizarAsync(id, dto);
            return componente == null ? NotFound() : Ok(componente);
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
