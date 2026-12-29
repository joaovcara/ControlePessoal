using Core.V1.Financeiro.CartaoCredito.Interfaces.Services;
using Core.V1.Financeiro.CartaoCredito.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CobrancaRecorrenteCartaoController : ControllerBase
    {
        private readonly ICobrancaRecorrenteCartaoService _cobrancaService;

        public CobrancaRecorrenteCartaoController(ICobrancaRecorrenteCartaoService cobrancaService)
        {
            _cobrancaService = cobrancaService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(CobrancaRecorrenteCartaoModel cobranca)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                cobranca.UsuarioId = usuarioId.Value;
                await _cobrancaService.AddAsync(cobranca);
                return Ok(new { message = "Cobrança recorrente cadastrada com sucesso!" });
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

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, CobrancaRecorrenteCartaoModel cobranca)
        {
            if (id == 0)
                return BadRequest("Informe um Id de cobrança válido.");

            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                cobranca.UsuarioId = usuarioId.Value;
                await _cobrancaService.UpdateAsync(id, cobranca);
                return Ok(new { message = "Cobrança recorrente alterada com sucesso!" });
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

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                await _cobrancaService.DeleteAsync(id, usuarioId.Value);
                return Ok(new { message = "Cobrança recorrente deletada com sucesso!" });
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

        [HttpGet("getByCartao/{idCartao}")]
        public async Task<IActionResult> GetByCartao(int idCartao)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                var cobrancas = await _cobrancaService.GetByCartaoAsync(idCartao, usuarioId.Value);
                return Ok(cobrancas);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("getById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                var cobranca = await _cobrancaService.GetByIdAsync(id, usuarioId.Value);
                return Ok(cobranca);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost("reajustar/{id}")]
        public async Task<IActionResult> Reajustar(int id, CobrancaRecorrenteReajusteRequest reajuste)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                reajuste.UsuarioId = usuarioId.Value;
                await _cobrancaService.ReajustarAsync(id, reajuste);
                return Ok(new { message = "Cobrança recorrente reajustada com sucesso!" });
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

        [HttpPost("desativar/{id}")]
        public async Task<IActionResult> Desativar(int id, [FromBody] CobrancaRecorrenteDesativarRequest? request)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                await _cobrancaService.DesativarAsync(id, usuarioId.Value, request?.RemoverMesVigente ?? false);
                return Ok(new { message = "Cobrança recorrente desativada com sucesso!" });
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

        [HttpPost("reativar/{id}")]
        public async Task<IActionResult> Reativar(int id)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                await _cobrancaService.ReativarAsync(id, usuarioId.Value);
                return Ok(new { message = "Cobrança recorrente reativada com sucesso!" });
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
