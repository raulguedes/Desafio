using Desafio.Domain.Interface.Factory;
using Desafio.Domain.Interface.Service;
using Desafio.Infra.CrossCuting;

namespace Desafio.Domain.Service
{
    public class ImpostoCalculoService : IImpostoCalculoService
    {
        private IImpostoCalculoFactory _impostoCalculoFactory;
        private readonly IEnumerable<IImpostoCalculoFactory> _factories;

        public ImpostoCalculoService(IImpostoCalculoFactory impostoCalculoFactory,
                                     IEnumerable<IImpostoCalculoFactory> factories)
        {
            _impostoCalculoFactory = impostoCalculoFactory;
            _factories = factories;
        }

        public decimal CalcularImposto(decimal valorTotalItens)
        {
            return _impostoCalculoFactory.Calcular(valorTotalItens);
        }

        public decimal CalcularImposto(decimal valorTotalItens, TipoImpostoCalculo tipo)
        {
            var factory = ObterFactoryPorTipo(tipo);
            return factory.Calcular(valorTotalItens);
        }

        public void SetFactory(IImpostoCalculoFactory impostoCalculoFactory)
        {
            _impostoCalculoFactory = impostoCalculoFactory;
        }

        public void SetFactory(TipoImpostoCalculo tipo)
        {
            _impostoCalculoFactory = ObterFactoryPorTipo(tipo);
        }

        public IImpostoCalculoFactory GetFactoryAtual()
        {
            return _impostoCalculoFactory;
        }

        public TipoImpostoCalculo GetTipoAtual()
        {
            return _impostoCalculoFactory.Tipo;
        }

        private IImpostoCalculoFactory ObterFactoryPorTipo(TipoImpostoCalculo tipo)
        {
            var factory = _factories.FirstOrDefault(f => f.Tipo == tipo);
            
            if (factory == null)
                throw new ArgumentException($"Calculo não encontrada para o tipo: {tipo}");
            
            return factory;
        }
    }
}
