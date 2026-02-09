using Desafio.Domain.Interface.Factory;
using Desafio.Infra.CrossCuting;

namespace Desafio.Domain.Factory
{
    public class ImpostoVigenteFactory : IImpostoCalculoFactory
    {
        public TipoImpostoCalculo Tipo => TipoImpostoCalculo.Vigente;

        public decimal Calcular(decimal valorTotalItens)
        {
            return valorTotalItens * 0.3m;
        }
    }
}
