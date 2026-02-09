using Desafio.Domain.Dto;
using Desafio.Infra.CrossCuting;
using Desafio.Infra.Data.Entities;

namespace Desafio.Domain.Interface.Service
{
    public interface IPedidoService
    {
        Task<List<Pedido>> ListarPedidosAsync();
        Task<List<Pedido>> ListarPedidosPorStatusAsync(PedidoStatus status);
        Task<Pedido?> ObterPedidoAsync(Guid id);
        Task<Pedido> CriarPedidoAsync(PedidoInputDto pedido);
        Task<bool> RemoverPedidoAsync(Guid id);
    }
}
