using Desafio.Infra.CrossCuting;
using Desafio.Infra.Data.Entities;

namespace Desafio.Domain.Interface.Repository
{
    public interface IPedidoRepository
    {
        Task<List<Pedido>> GetAllAsync();
        Task<List<Pedido>> GetByStatusAsync(PedidoStatus status);
        Task<Pedido?> GetByIdAsync(Guid id);
        Task<Pedido?> GetByPedidoIdAsync(int pedidoId);
        Task<Pedido> AddAsync(Pedido pedido);
        Task DeleteAsync(Guid id);
    }
}
