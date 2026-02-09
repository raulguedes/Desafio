using Desafio.Domain.Interface.Factory;
using Desafio.Infra.CrossCuting;

namespace Desafio.Domain.Factory
{
    public class ImpostoReformaTributariaFactory : IImpostoCalculoFactory
    {
        public TipoImpostoCalculo Tipo => TipoImpostoCalculo.ReformaTributaria;

        public decimal Calcular(decimal valorTotalItens)
        {
            return valorTotalItens * 0.2m;
        }
    }
}
