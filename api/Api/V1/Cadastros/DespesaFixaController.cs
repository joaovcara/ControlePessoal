using Core.V1.Cadastros.DespesaFixa.Interfaces.Services;
using Core.V1.Cadastros.DespesaFixa.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DespesaFixaController : ControllerBase
    {
        private readonly IDespesaFixaService _despesaFixaService;

        public DespesaFixaController(IDespesaFixaService despesaFixaService)
        {
            _despesaFixaService = despesaFixaService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(DespesaFixaModel despesaFixa)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                despesaFixa.UsuarioId = usuarioId.Value;
                await _despesaFixaService.AddAsync(despesaFixa);
                return Ok(new { message = "Despesa fixa cadastrada com sucesso!" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, DespesaFixaModel despesaFixa)
        {
            if (id == 0)
                return BadRequest("Informe um Id de despesa fixa válido.");

            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                despesaFixa.UsuarioId = usuarioId.Value;
                await _despesaFixaService.UpdateAsync(id, despesaFixa);
                return Ok(new { message = "Despesa fixa alterada com sucesso!" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                await _despesaFixaService.DeleteAsync(id, usuarioId.Value);
                return Ok(new { message = "Despesa fixa deletada com sucesso!" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll()
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            var despesasFixas = await _despesaFixaService.GetAllAsync(usuarioId.Value);
            return Ok(despesasFixas);
        }

        [HttpGet("getById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            var despesaFixa = await _despesaFixaService.GetByIdAsync(id, usuarioId.Value);
            return Ok(despesaFixa);
        }

        [HttpPost("desativar/{id}")]
        public async Task<IActionResult> Desativar(int id, [FromBody] DespesaFixaDesativarRequest request)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            await _despesaFixaService.DesativarAsync(id, usuarioId.Value, request.RemoverMesVigente);
            return Ok(new { message = "Despesa fixa desativada com sucesso!" });
        }

        [HttpPost("reativar/{id}")]
        public async Task<IActionResult> Reativar(int id)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            await _despesaFixaService.ReativarAsync(id, usuarioId.Value);
            return Ok(new { message = "Despesa fixa reativada com sucesso!" });
        }

        private int? ObterUsuarioId()
        {
            var userIdClaim = User.FindFirst("Id");
            if (userIdClaim == null)
                return null;

            return int.Parse(userIdClaim.Value);
        }
    }
}
