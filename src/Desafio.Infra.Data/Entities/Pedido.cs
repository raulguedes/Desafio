using Desafio.Infra.CrossCuting;
using System.ComponentModel.DataAnnotations;

namespace Desafio.Infra.Data.Entities
{
    public class Pedido
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public int PedidoId { get; set; }

        [Required]
        public int ClienteId { get; set; }

        [Required]
        public List<ItemPedido> Itens { get; set; } = [];

        public decimal Imposto { get; set; }

        [Required]
        public PedidoStatus Status { get; set; } = PedidoStatus.Criado;

        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    }
}
