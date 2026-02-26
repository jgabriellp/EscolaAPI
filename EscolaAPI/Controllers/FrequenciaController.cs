using EscolaAPI.Dtos.Frequencia;
using EscolaAPI.Helpers;
using EscolaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscolaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FrequenciaController : ControllerBase
    {
        private readonly IFrequenciaService _service;

        public FrequenciaController(IFrequenciaService service) => _service = service;

        [HttpGet("aluno/{alunoId}")]
        public async Task<IActionResult> GetByAlunoEMes(int alunoId, [FromQuery] int ano, [FromQuery] int mes)
        {
            var perfil = User.GetPerfil();
            if (perfil == "Aluno" && User.GetVinculoId() != alunoId)
                return Forbid();

            var registros = await _service.GetByAlunoEMesAsync(alunoId, ano, mes);
            return Ok(registros);
        }

        [HttpGet("aluno/{alunoId}/ano/{ano}")]
        public async Task<IActionResult> GetByAlunoEAno(int alunoId, int ano)
        {
            var perfil = User.GetPerfil();
            if (perfil == "Aluno" && User.GetVinculoId() != alunoId)
                return Forbid();

            var registros = await _service.GetByAlunoEAnoAsync(alunoId, ano);
            return Ok(registros);
        }

        [HttpGet("turma/{turmaId}")]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> GetByTurmaEData(int turmaId, [FromQuery] DateOnly data)
            => Ok(await _service.GetByTurmaEDataAsync(turmaId, data));

        [HttpPost]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> Lancar([FromBody] LancarFrequenciaDto dto)
            => Ok(await _service.LancarAsync(dto));

        [HttpPost("turma")]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> LancarTurma([FromBody] LancarFrequenciaTurmaDto dto)
        {
            await _service.LancarTurmaAsync(dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Coordenador")]
        public async Task<IActionResult> Deletar(int id)
        {
            var deletado = await _service.DeletarAsync(id);
            return deletado ? NoContent() : NotFound();
        }
    }
}
