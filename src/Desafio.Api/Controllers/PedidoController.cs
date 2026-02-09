using Desafio.Domain.Dto;
using Desafio.Domain.Interface.Service;
using Desafio.Infra.CrossCuting;
using Microsoft.AspNetCore.Mvc;

namespace Desafio.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoService _pedidoService;

        public PedidoController(IPedidoService pedidoService) => _pedidoService = pedidoService;

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] PedidoStatus? status = null)
        {
            if (!status.HasValue)
                return Ok(await _pedidoService.ListarPedidosAsync());

            return Ok(await _pedidoService.ListarPedidosPorStatusAsync(status.Value));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var pedido = await _pedidoService.ObterPedidoAsync(id);
            return pedido == null ? NotFound() : Ok(pedido);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PedidoInputDto pedido)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var criado = await _pedidoService.CriarPedidoAsync(pedido);
            return CreatedAtAction(nameof(Get), new { id = criado.Id }, criado);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var removido = await _pedidoService.RemoverPedidoAsync(id);
            return removido ? NoContent() : NotFound();
        }
    }
}
