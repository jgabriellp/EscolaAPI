using EscolaAPI.Dtos.Nota;
using EscolaAPI.Helpers;
using EscolaAPI.Model;
using EscolaAPI.Repositories.Interfaces;
using EscolaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscolaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotasController : ControllerBase
    {
        private readonly INotaService _notaService;
        private readonly IProfessorRepository _professorRepo;
        private readonly IAlunoRepository _alunoRepo;

        public NotasController(
            INotaService notaService,
            IProfessorRepository professorRepo,
            IAlunoRepository alunoRepo)
        {
            _notaService = notaService;
            _professorRepo = professorRepo;
            _alunoRepo = alunoRepo;
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> LancarOuAtualizar([FromBody] LancarNotaDto dto)
        {
            var perfil = User.GetPerfil();
            if (perfil == "Professor")
            {
                var professorId = User.GetVinculoId()!.Value;

                // Busca o aluno para obter a TurmaId
                var aluno = await _alunoRepo.GetByIdAsync(dto.AlunoId);
                if (aluno == null)
                    return NotFound(new { message = "Aluno não encontrado." });

                // Valida se o professor leciona aquele componente naquela turma
                var temAcesso = await _professorRepo.TemAcessoAComponenteAsync(
                    professorId, aluno.TurmaId, dto.ComponenteCurricularId);

                if (!temAcesso)
                    return Forbid();
            }

            var nota = await _notaService.LancarOuAtualizarAsync(dto);
            return Ok(nota);
        }

        [HttpGet("turma/{turmaId}/componente/{componenteId}")]
        [Authorize(Roles = "Admin,Coordenador,Professor")]
        public async Task<IActionResult> GetByTurmaEComponente(
            int turmaId,
            int componenteId,
            [FromQuery] int ano)
        {
            var perfil = User.GetPerfil();
            if (perfil == "Professor")
            {
                var professorId = User.GetVinculoId()!.Value;
                var temAcesso = await _professorRepo.TemAcessoAComponenteAsync(
                    professorId, turmaId, componenteId);

                if (!temAcesso) return Forbid();
            }

            var notas = await _notaService.GetByTurmaEComponenteAsync(turmaId, componenteId, ano);
            return Ok(notas);
        }

        [HttpGet("boletim/{alunoId}")]
        public async Task<IActionResult> GetBoletim(int alunoId, [FromQuery] int ano)
        {
            var perfil = User.GetPerfil();

            // Aluno só pode ver o próprio boletim
            if (perfil == "Aluno" && User.GetVinculoId() != alunoId)
                return Forbid();

            // Professor só pode ver boletim de alunos das suas turmas
            if (perfil == "Professor")
            {
                var professorId = User.GetVinculoId()!.Value;
                var aluno = await _alunoRepo.GetByIdAsync(alunoId);
                if (aluno == null)
                    return NotFound(new { message = "Aluno não encontrado." });

                var temAcesso = await _professorRepo.TemAcessoATurmaAsync(professorId, aluno.TurmaId);
                if (!temAcesso) return Forbid();
            }

            var boletim = await _notaService.GetBoletimAsync(alunoId, ano);
            return Ok(boletim);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,Coordenador")]
        public async Task<IActionResult> Deletar(int id)
        {
            var deletado = await _notaService.DeletarAsync(id);
            return deletado ? NoContent() : NotFound();
        }
    }
}
