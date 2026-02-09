using Desafio.Domain.Interface.Factory;
using Desafio.Domain.Service;
using Desafio.Infra.CrossCuting;
using Moq;

namespace Desafio.Test.Service
{
    public class ImpostoCalculoServiceTests
    {
        private readonly Mock<IImpostoCalculoFactory> _factoryMock;
        private readonly List<IImpostoCalculoFactory> _factories;
        private readonly ImpostoCalculoService _impostoCalculoService;

        public ImpostoCalculoServiceTests()
        {
            _factoryMock = new Mock<IImpostoCalculoFactory>();
            _factoryMock.Setup(f => f.Tipo).Returns(TipoImpostoCalculo.Vigente);
            _factoryMock.Setup(f => f.Calcular(It.IsAny<decimal>())).Returns(10.00m);

            var factory1 = new Mock<IImpostoCalculoFactory>();
            factory1.Setup(f => f.Tipo).Returns(TipoImpostoCalculo.Vigente);
            factory1.Setup(f => f.Calcular(It.IsAny<decimal>())).Returns(10.00m);

            var factory2 = new Mock<IImpostoCalculoFactory>();
            factory2.Setup(f => f.Tipo).Returns(TipoImpostoCalculo.ReformaTributaria);
            factory2.Setup(f => f.Calcular(It.IsAny<decimal>())).Returns(15.00m);

            var factory3 = new Mock<IImpostoCalculoFactory>();
            factory3.Setup(f => f.Tipo).Returns(TipoImpostoCalculo.Simplificado);
            factory3.Setup(f => f.Calcular(It.IsAny<decimal>())).Returns(5.00m);

            var factory4 = new Mock<IImpostoCalculoFactory>();
            factory4.Setup(f => f.Tipo).Returns(TipoImpostoCalculo.Progressivo);
            factory4.Setup(f => f.Calcular(It.IsAny<decimal>())).Returns(12.00m);

            _factories = new List<IImpostoCalculoFactory>
            {
                factory1.Object,
                factory2.Object,
                factory3.Object,
                factory4.Object
            };

            _impostoCalculoService = new ImpostoCalculoService(_factoryMock.Object, _factories);
        }

        [Fact]
        public void CalcularImposto_DeveUsarFactoryPadraoQuandoNaoEspecificado()
        {
            var valorTotal = 100.00m;

            var resultado = _impostoCalculoService.CalcularImposto(valorTotal);

            Assert.Equal(10.00m, resultado);
            _factoryMock.Verify(f => f.Calcular(valorTotal), Times.Once);
        }

        [Fact]
        public void CalcularImposto_DeveUsarFactoryEspecificadaPorTipo()
        {
            var valorTotal = 100.00m;
            var tipo = TipoImpostoCalculo.Simplificado;

            var resultado = _impostoCalculoService.CalcularImposto(valorTotal, tipo);

            Assert.Equal(5.00m, resultado);
        }

        [Theory]
        [InlineData(TipoImpostoCalculo.Vigente, 10.00)]
        [InlineData(TipoImpostoCalculo.ReformaTributaria, 15.00)]
        [InlineData(TipoImpostoCalculo.Simplificado, 5.00)]
        [InlineData(TipoImpostoCalculo.Progressivo, 12.00)]
        public void CalcularImposto_DeveRetornarValorCorretoParaCadaTipo(TipoImpostoCalculo tipo, decimal impostoEsperado)
        {
            var valorTotal = 100.00m;

            var resultado = _impostoCalculoService.CalcularImposto(valorTotal, tipo);

            Assert.Equal(impostoEsperado, resultado);
        }

        [Fact]
        public void CalcularImposto_DeveLancarExcecaoQuandoTipoNaoEncontrado()
        {
            var valorTotal = 100.00m;
            var tipoInvalido = (TipoImpostoCalculo)999;

            var exception = Assert.Throws<ArgumentException>(() => _impostoCalculoService.CalcularImposto(valorTotal, tipoInvalido));

            Assert.Contains("Calculo não encontrada para o tipo:", exception.Message);
        }

        [Fact]
        public void SetFactory_DeveDefinirFactoryAtual()
        {
            var novaFactory = new Mock<IImpostoCalculoFactory>();
            novaFactory.Setup(f => f.Tipo).Returns(TipoImpostoCalculo.ReformaTributaria);
            novaFactory.Setup(f => f.Calcular(It.IsAny<decimal>())).Returns(20.00m);

            _impostoCalculoService.SetFactory(novaFactory.Object);

            var resultado = _impostoCalculoService.CalcularImposto(100.00m);

            Assert.Equal(20.00m, resultado);
        }

        [Fact]
        public void SetFactory_PorTipo_DeveDefinirFactoryAtual()
        {
            var tipo = TipoImpostoCalculo.Simplificado;

            _impostoCalculoService.SetFactory(tipo);

            var resultado = _impostoCalculoService.CalcularImposto(100.00m);

            Assert.Equal(5.00m, resultado);
        }

        [Fact]
        public void SetFactory_PorTipo_DeveLancarExcecaoQuandoTipoNaoEncontrado()
        {
            var tipoInvalido = (TipoImpostoCalculo)999;

            var exception = Assert.Throws<ArgumentException>(() => _impostoCalculoService.SetFactory(tipoInvalido));

            Assert.Contains("Calculo não encontrada para o tipo:", exception.Message);
        }

        [Fact]
        public void GetFactoryAtual_DeveRetornarFactoryAtual()
        {
            var factoryAtual = _impostoCalculoService.GetFactoryAtual();

            Assert.NotNull(factoryAtual);
            Assert.Equal(_factoryMock.Object, factoryAtual);
        }

        [Fact]
        public void GetTipoAtual_DeveRetornarTipoDaFactoryAtual()
        {
            var tipoAtual = _impostoCalculoService.GetTipoAtual();

            Assert.Equal(TipoImpostoCalculo.Vigente, tipoAtual);
        }

        [Fact]
        public void GetTipoAtual_DeveRetornarTipoCorretoAposAlterarFactory()
        {
            var novoTipo = TipoImpostoCalculo.Progressivo;

            _impostoCalculoService.SetFactory(novoTipo);
            var tipoAtual = _impostoCalculoService.GetTipoAtual();

            Assert.Equal(novoTipo, tipoAtual);
        }

        [Fact]
        public void CalcularImposto_DeveUsarFactoryAtualizadaAposSetFactory()
        {
            var valorTotal = 100.00m;
            var novoTipo = TipoImpostoCalculo.ReformaTributaria;

            _impostoCalculoService.SetFactory(novoTipo);
            var resultado = _impostoCalculoService.CalcularImposto(valorTotal);

            Assert.Equal(15.00m, resultado);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(50.00)]
        [InlineData(100.00)]
        [InlineData(1000.00)]
        [InlineData(10000.00)]
        public void CalcularImposto_DeveCalcularCorretamenteParaDiferentesValores(decimal valorTotal)
        {
            var factoryMock = new Mock<IImpostoCalculoFactory>();
            factoryMock.Setup(f => f.Tipo).Returns(TipoImpostoCalculo.Vigente);
            factoryMock.Setup(f => f.Calcular(valorTotal)).Returns(valorTotal * 0.1m);

            var factories = new List<IImpostoCalculoFactory> { factoryMock.Object };
            var service = new ImpostoCalculoService(factoryMock.Object, factories);

            var resultado = service.CalcularImposto(valorTotal);

            Assert.Equal(valorTotal * 0.1m, resultado);
            factoryMock.Verify(f => f.Calcular(valorTotal), Times.Once);
        }

        [Fact]
        public void Constructor_DeveInicializarComFactoryPadrao()
        {
            var factory = _impostoCalculoService.GetFactoryAtual();

            Assert.NotNull(factory);
            Assert.Equal(TipoImpostoCalculo.Vigente, factory.Tipo);
        }

        [Fact]
        public void SetFactory_DevePermitirAlternarEntreMultiplasFactories()
        {
            _impostoCalculoService.SetFactory(TipoImpostoCalculo.Simplificado);
            Assert.Equal(TipoImpostoCalculo.Simplificado, _impostoCalculoService.GetTipoAtual());

            _impostoCalculoService.SetFactory(TipoImpostoCalculo.Progressivo);
            Assert.Equal(TipoImpostoCalculo.Progressivo, _impostoCalculoService.GetTipoAtual());

            _impostoCalculoService.SetFactory(TipoImpostoCalculo.ReformaTributaria);
            Assert.Equal(TipoImpostoCalculo.ReformaTributaria, _impostoCalculoService.GetTipoAtual());
        }

        [Fact]
        public void CalcularImposto_ComTipoEspecifico_NaoDeveAlterarFactoryAtual()
        {
            var factoryOriginal = _impostoCalculoService.GetFactoryAtual();
            var tipoOriginal = _impostoCalculoService.GetTipoAtual();

            _impostoCalculoService.CalcularImposto(100.00m, TipoImpostoCalculo.Simplificado);

            var factoryDepois = _impostoCalculoService.GetFactoryAtual();
            var tipoDepois = _impostoCalculoService.GetTipoAtual();

            Assert.Equal(factoryOriginal, factoryDepois);
            Assert.Equal(tipoOriginal, tipoDepois);
        }
    }
}
