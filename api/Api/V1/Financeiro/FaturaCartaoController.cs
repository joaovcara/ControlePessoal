using Core.V1.Financeiro.CartaoCredito.Interfaces.Services;
using Core.V1.Financeiro.CartaoCredito.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class FaturaCartaoController : ControllerBase
    {
        private readonly IFaturaCartaoService _faturaCartaoService;

        public FaturaCartaoController(IFaturaCartaoService faturaCartaoService)
        {
            _faturaCartaoService = faturaCartaoService;
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] int idCartao, [FromQuery] DateTime? competencia)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                var fatura = await _faturaCartaoService.GetAsync(idCartao, usuarioId.Value, competencia ?? DateTime.Today);
                return Ok(fatura);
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

        [HttpGet("dashboard")]
        public async Task<IActionResult> Dashboard([FromQuery] DateTime? competencia)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            var dashboard = await _faturaCartaoService.GetDashboardAsync(usuarioId.Value, competencia ?? DateTime.Today);
            return Ok(dashboard);
        }

        [HttpPost("pagamento/{id}")]
        public async Task<IActionResult> Pagamento(int id, [FromBody] FaturaPagamentoRequest pagamento)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                pagamento.UsuarioId = usuarioId.Value;
                await _faturaCartaoService.PagarAsync(id, pagamento);
                return Ok(new { message = "Pagamento registrado com sucesso!" });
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

        [HttpPost("pagamento/{idFatura}/estornar/{idMovimento}")]
        public async Task<IActionResult> EstornarPagamento(int idFatura, int idMovimento)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                await _faturaCartaoService.EstornarPagamentoAsync(idFatura, idMovimento, usuarioId.Value);
                return Ok(new { message = "Pagamento estornado com sucesso!" });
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

        private int? ObterUsuarioId()
        {
            var userIdClaim = User.FindFirst("Id");
            if (userIdClaim == null)
                return null;

            return int.Parse(userIdClaim.Value);
        }
    }
}
