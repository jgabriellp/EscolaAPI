using EscolaAPI.Dtos.Usuario;
using EscolaAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EscolaAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin,Coordenador")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuariosController(IUsuarioService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var usuario = await _service.GetByIdAsync(id);
            return usuario == null ? NotFound() : Ok(usuario);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarUsuarioDto dto)
        {
            var usuario = await _service.AtualizarAsync(id, dto);
            return usuario == null ? NotFound() : Ok(usuario);
        }

        [HttpPatch("{id}/ativar")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Ativar(int id)
        {
            var usuario = await _service.AlterarStatusAsync(id, ativo: true);
            return usuario == null ? NotFound() : Ok(usuario);
        }

        [HttpPatch("{id}/desativar")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Desativar(int id)
        {
            var usuario = await _service.AlterarStatusAsync(id, ativo: false);
            return usuario == null ? NotFound() : Ok(usuario);
        }

        [HttpPatch("{id}/resetar-senha")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResetarSenha(int id, [FromBody] ResetarSenhaDto dto)
        {
            await _service.ResetarSenhaAsync(id, dto);
            return Ok(new { message = "Senha resetada com sucesso." });
        }
    }
}
