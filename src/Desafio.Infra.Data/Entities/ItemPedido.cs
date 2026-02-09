using System.ComponentModel.DataAnnotations;

namespace Desafio.Infra.Data.Entities
{
    public class ItemPedido
    {
        [Required]
        public int ProdutoId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantidade { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Valor { get; set; }
    }
}
