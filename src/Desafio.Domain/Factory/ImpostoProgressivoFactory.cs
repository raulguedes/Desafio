using Desafio.Domain.Interface.Factory;
using Desafio.Infra.CrossCuting;

namespace Desafio.Domain.Factory
{
    public class ImpostoProgressivoFactory : IImpostoCalculoFactory
    {
        public TipoImpostoCalculo Tipo => TipoImpostoCalculo.Progressivo;

        public decimal Calcular(decimal valorTotalItens)
        {
            if (valorTotalItens <= 1000m)
                return valorTotalItens * 0.10m;
            
            if (valorTotalItens <= 5000m)
                return valorTotalItens * 0.20m;
            
            if (valorTotalItens <= 10000m)
                return valorTotalItens * 0.25m;
            
            return valorTotalItens * 0.30m;
        }
    }
}
