using Desafio.Domain.Interface.Factory;
using Desafio.Infra.CrossCuting;

namespace Desafio.Domain.Factory
{
    public class ImpostoSimplificadoFactory : IImpostoCalculoFactory
    {
        public TipoImpostoCalculo Tipo => TipoImpostoCalculo.Simplificado;

        public decimal Calcular(decimal valorTotalItens)
        {
            return valorTotalItens * 0.15m;
        }
    }
}
