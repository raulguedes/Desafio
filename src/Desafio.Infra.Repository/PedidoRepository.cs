using Desafio.Domain.Interface.Repository;
using Desafio.Infra.CrossCuting;
using Desafio.Infra.Data.Context;
using Desafio.Infra.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Desafio.Infra.Repository
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly DesafioContext _context;

        public PedidoRepository(DesafioContext context) => _context = context;

        public async Task<List<Pedido>> GetAllAsync() => await _context.Pedidos.Include(p => p.Itens).ToListAsync();

        public async Task<List<Pedido>> GetByStatusAsync(PedidoStatus status) => await _context.Pedidos.Include(p => p.Itens)
                                                                                                  .Where(p => p.Status == status)
                                                                                                  .ToListAsync();

        public async Task<Pedido?> GetByIdAsync(Guid id) => await _context.Pedidos.Include(p => p.Itens)
                                                                                  .FirstOrDefaultAsync(p => p.Id == id);

        public async Task<Pedido?> GetByPedidoIdAsync(int pedidoId) => await _context.Pedidos.FirstOrDefaultAsync(p => p.PedidoId == pedidoId);

        public async Task<Pedido> AddAsync(Pedido pedido)
        {
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
            return pedido;
        }

        public async Task DeleteAsync(Guid id)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido != null)
            {
                _context.Pedidos.Remove(pedido);
                await _context.SaveChangesAsync();
            }
        }
    }
}
