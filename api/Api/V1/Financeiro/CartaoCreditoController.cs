using Core.V1.Financeiro.CartaoCredito.Interfaces.Services;
using Core.V1.Financeiro.CartaoCredito.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CartaoCreditoController : ControllerBase
    {
        private readonly ICartaoCreditoService _cartaoCreditoService;

        public CartaoCreditoController(ICartaoCreditoService cartaoCreditoService)
        {
            _cartaoCreditoService = cartaoCreditoService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(CartaoCreditoModel cartao)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                cartao.UsuarioId = usuarioId.Value;
                await _cartaoCreditoService.AddAsync(cartao);
                return Ok(new { message = "Cartão cadastrado com sucesso!" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, CartaoCreditoModel cartao)
        {
            if (id == 0)
                return BadRequest("Informe um Id de cartão válido.");

            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                cartao.UsuarioId = usuarioId.Value;
                await _cartaoCreditoService.UpdateAsync(id, cartao);
                return Ok(new { message = "Cartão alterado com sucesso!" });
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
                await _cartaoCreditoService.DeleteAsync(id, usuarioId.Value);
                return Ok(new { message = "Cartão deletado com sucesso!" });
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

        [HttpGet("getAll")]
        public async Task<IActionResult> GetAll()
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            var cartoes = await _cartaoCreditoService.GetAllAsync(usuarioId.Value);
            return Ok(cartoes);
        }

        [HttpGet("getById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var usuarioId = ObterUsuarioId();
            if (usuarioId == null)
                return Unauthorized("Usuário não autenticado.");

            try
            {
                var cartao = await _cartaoCreditoService.GetByIdAsync(id, usuarioId.Value);
                return Ok(cartao);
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
