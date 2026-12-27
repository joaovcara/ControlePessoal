using Core.V1.Financeiro.CartaoCredito.Interfaces.Services;
using Core.V1.Financeiro.CartaoCredito.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CompraCartaoController : ControllerBase
    {
        private readonly ICompraCartaoService _compraCartaoService;

        public CompraCartaoController(ICompraCartaoService compraCartaoService)
        {
            _compraCartaoService = compraCartaoService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(CompraCartaoModel compra)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                compra.UsuarioId = usuarioId.Value;
                await _compraCartaoService.AddAsync(compra);
                return Ok(new { message = "Compra cadastrada com sucesso!" });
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
        public async Task<IActionResult> Update(int id, CompraCartaoModel compra)
        {
            if (id == 0)
                return BadRequest("Informe um Id de compra válido.");

            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                compra.UsuarioId = usuarioId.Value;
                await _compraCartaoService.UpdateAsync(id, compra);
                return Ok(new { message = "Compra alterada com sucesso!" });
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
                await _compraCartaoService.DeleteAsync(id, usuarioId.Value);
                return Ok(new { message = "Compra deletada com sucesso!" });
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
                var compras = await _compraCartaoService.GetByCartaoAsync(idCartao, usuarioId.Value);
                return Ok(compras);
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
                var compra = await _compraCartaoService.GetByIdAsync(id, usuarioId.Value);
                return Ok(compra);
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
