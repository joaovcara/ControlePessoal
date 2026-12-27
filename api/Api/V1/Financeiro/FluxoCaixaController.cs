using Core.V1.Financeiro.FluxoCaixa.Interfaces.Services;
using Core.V1.Financeiro.FluxoCaixa.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class FluxoCaixaController : ControllerBase
    {
        private readonly IFluxoCaixaService _fluxoCaixaService;

        public FluxoCaixaController(IFluxoCaixaService fluxoCaixaService)
        {
            _fluxoCaixaService = fluxoCaixaService;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] DateTime? competencia, [FromQuery] int? idConta)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                var fluxo = await _fluxoCaixaService.GetAsync(usuarioId.Value, competencia ?? DateTime.Today, idConta);
                return Ok(fluxo);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("ajuste")]
        public async Task<IActionResult> AddAjuste([FromBody] AjusteContaRequest ajuste)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                ajuste.UsuarioId = usuarioId.Value;
                await _fluxoCaixaService.AddAjusteAsync(ajuste);
                return Ok(new { message = "Ajuste registrado com sucesso!" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("ajuste/{id}")]
        public async Task<IActionResult> DeleteAjuste(int id)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                await _fluxoCaixaService.DeleteAjusteAsync(id, usuarioId.Value);
                return Ok(new { message = "Ajuste excluído com sucesso!" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("transferencia")]
        public async Task<IActionResult> AddTransferencia([FromBody] TransferenciaContaRequest transferencia)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                transferencia.UsuarioId = usuarioId.Value;
                await _fluxoCaixaService.AddTransferenciaAsync(transferencia);
                return Ok(new { message = "Transferência registrada com sucesso!" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("transferencia/{id}")]
        public async Task<IActionResult> DeleteTransferencia(int id)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                await _fluxoCaixaService.DeleteTransferenciaAsync(id, usuarioId.Value);
                return Ok(new { message = "Transferência excluída com sucesso!" });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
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
