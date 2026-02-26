using EscolaAPI.Dtos.Relatorio;
using EscolaAPI.Helpers;
using EscolaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscolaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RelatoriosDesenvolvimentoController : ControllerBase
    {
        private readonly IRelatorioDesenvolvimentoService _service;

        public RelatoriosDesenvolvimentoController(IRelatorioDesenvolvimentoService service)
            => _service = service;

        [HttpGet("aluno/{alunoId}")]
        public async Task<IActionResult> GetByAluno(int alunoId, [FromQuery] int ano)
        {
            var perfil = User.GetPerfil();
            if (perfil == "Aluno" && User.GetVinculoId() != alunoId)
                return Forbid();

            return Ok(await _service.GetByAlunoAsync(alunoId, ano));
        }

        [HttpGet("aluno/{alunoId}/bimestre/{bimestre}")]
        public async Task<IActionResult> GetByAlunoEBimestre(int alunoId, int bimestre, [FromQuery] int ano)
        {
            var perfil = User.GetPerfil();
            if (perfil == "Aluno" && User.GetVinculoId() != alunoId)
                return Forbid();

            var relatorio = await _service.GetByAlunoEBimestreAsync(alunoId, ano, bimestre);
            return relatorio == null ? NotFound() : Ok(relatorio);
        }

        [HttpGet("turma/{turmaId}/bimestre/{bimestre}")]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> GetByTurmaEBimestre(int turmaId, int bimestre, [FromQuery] int ano)
            => Ok(await _service.GetByTurmaEBimestreAsync(turmaId, ano, bimestre));

        [HttpPost]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> Salvar([FromBody] SalvarRelatorioDto dto)
            => Ok(await _service.SalvarAsync(dto));

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Coordenador")]
        public async Task<IActionResult> Deletar(int id)
        {
            var deletado = await _service.DeletarAsync(id);
            return deletado ? NoContent() : NotFound();
        }
    }
}
