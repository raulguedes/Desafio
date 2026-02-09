using Desafio.Domain.Interface.Factory;
using Desafio.Infra.CrossCuting;

namespace Desafio.Domain.Interface.Service
{
    public interface IImpostoCalculoService
    {
        decimal CalcularImposto(decimal valorTotalItens);
        decimal CalcularImposto(decimal valorTotalItens, TipoImpostoCalculo tipo);
        void SetFactory(IImpostoCalculoFactory factory);
        void SetFactory(TipoImpostoCalculo tipo);
        IImpostoCalculoFactory GetFactoryAtual();
        TipoImpostoCalculo GetTipoAtual();
    }
}
