using System.ComponentModel.DataAnnotations;

namespace Desafio.Domain.Dto
{
    public class PedidoInputDto
    {
        [Required(ErrorMessage = "O pedidoId é obrigatório.")]
        public int PedidoId { get; set; }

        [Required(ErrorMessage = "O clienteId é obrigatório.")]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "A lista de itens do pedido é obrigatória.")]
        [MinLength(1, ErrorMessage = "O pedido deve conter ao menos um item.")]
        public List<ItemPedidoInputDto> Itens { get; set; } = [];
    }
}
