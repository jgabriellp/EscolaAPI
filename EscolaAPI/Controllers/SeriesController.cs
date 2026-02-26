using EscolaAPI.Dtos.Serie;
using EscolaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscolaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SeriesController : ControllerBase
    {
        private readonly ISerieService _service;

        public SeriesController(ISerieService service) => _service = service;

        [HttpGet]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> GetById(int id)
        {
            var serie = await _service.GetByIdAsync(id);
            return serie == null ? NotFound() : Ok(serie);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Criar([FromBody] CriarSerieDto dto)
        {
            var serie = await _service.CriarAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = serie.Id }, serie);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarSerieDto dto)
        {
            var serie = await _service.AtualizarAsync(id, dto);
            return serie == null ? NotFound() : Ok(serie);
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
