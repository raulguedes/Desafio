using AutoMapper;
using Desafio.Domain.Dto;
using Desafio.Domain.Interface.Repository;
using Desafio.Domain.Interface.Service;
using Desafio.Domain.Service;
using Desafio.Infra.CrossCuting;
using Desafio.Infra.Data.Entities;
using Moq;

namespace Desafio.Test.Service
{
    public class PedidoServiceTests
    {
        private readonly Mock<IMapper> _mapperMock;
        private readonly Mock<IPedidoRepository> _repositoryMock;
        private readonly Mock<IImpostoCalculoService> _impostoCalculoServiceMock;
        private readonly PedidoService _pedidoService;

        public PedidoServiceTests()
        {
            _mapperMock = new Mock<IMapper>();
            _repositoryMock = new Mock<IPedidoRepository>();
            _impostoCalculoServiceMock = new Mock<IImpostoCalculoService>();
            _pedidoService = new PedidoService(_mapperMock.Object, _repositoryMock.Object, _impostoCalculoServiceMock.Object);
        }

        [Fact]
        public async Task ListarPedidosAsync_DeveRetornarListaDePedidos()
        {
            var pedidosEsperados = new List<Pedido>
            {
                new() { Id = Guid.NewGuid(), PedidoId = 1, ClienteId = 100, Status = PedidoStatus.Criado },
                new() { Id = Guid.NewGuid(), PedidoId = 2, ClienteId = 101, Status = PedidoStatus.Aprovado }
            };

            _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(pedidosEsperados);

            var resultado = await _pedidoService.ListarPedidosAsync();

            Assert.NotNull(resultado);
            Assert.Equal(2, resultado.Count);
            Assert.Equal(pedidosEsperados, resultado);
            _repositoryMock.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task ListarPedidosPorStatusAsync_DeveRetornarPedidosPorStatus()
        {
            var status = PedidoStatus.Criado;
            var pedidosEsperados = new List<Pedido>
            {
                new() { Id = Guid.NewGuid(), PedidoId = 1, ClienteId = 100, Status = PedidoStatus.Criado }
            };

            _repositoryMock.Setup(r => r.GetByStatusAsync(status)).ReturnsAsync(pedidosEsperados);

            var resultado = await _pedidoService.ListarPedidosPorStatusAsync(status);

            Assert.NotNull(resultado);
            Assert.Single(resultado);
            Assert.All(resultado, p => Assert.Equal(PedidoStatus.Criado, p.Status));
            _repositoryMock.Verify(r => r.GetByStatusAsync(status), Times.Once);
        }

        [Fact]
        public async Task ObterPedidoAsync_DeveRetornarPedidoQuandoExiste()
        {
            var pedidoId = Guid.NewGuid();
            var pedidoEsperado = new Pedido
            {
                Id = pedidoId,
                PedidoId = 1,
                ClienteId = 100,
                Status = PedidoStatus.Criado
            };

            _repositoryMock.Setup(r => r.GetByIdAsync(pedidoId)).ReturnsAsync(pedidoEsperado);

            var resultado = await _pedidoService.ObterPedidoAsync(pedidoId);

            Assert.NotNull(resultado);
            Assert.Equal(pedidoId, resultado.Id);
            Assert.Equal(1, resultado.PedidoId);
            _repositoryMock.Verify(r => r.GetByIdAsync(pedidoId), Times.Once);
        }

        [Fact]
        public async Task ObterPedidoAsync_DeveRetornarNullQuandoNaoExiste()
        {
            var pedidoId = Guid.NewGuid();

            _repositoryMock.Setup(r => r.GetByIdAsync(pedidoId)).ReturnsAsync((Pedido?)null);

            var resultado = await _pedidoService.ObterPedidoAsync(pedidoId);

            Assert.Null(resultado);
            _repositoryMock.Verify(r => r.GetByIdAsync(pedidoId), Times.Once);
        }

        [Fact]
        public async Task CriarPedidoAsync_DeveCriarPedidoComSucesso()
        {
            var pedidoInputDto = new PedidoInputDto
            {
                PedidoId = 1,
                ClienteId = 100,
                Itens = new List<ItemPedidoInputDto>
                {
                    new() { ProdutoId = 1, Quantidade = 2, Valor = 50.00m }
                }
            };

            var pedidoMapeado = new Pedido
            {
                PedidoId = 1,
                ClienteId = 100,
                Itens = new List<ItemPedido>
                {
                    new() { ProdutoId = 1, Quantidade = 2, Valor = 50.00m }
                }
            };

            var pedidoSalvo = new Pedido
            {
                Id = Guid.NewGuid(),
                PedidoId = 1,
                ClienteId = 100,
                Itens = pedidoMapeado.Itens,
                Imposto = 10.00m,
                Status = PedidoStatus.Criado
            };

            _repositoryMock.Setup(r => r.GetByPedidoIdAsync(pedidoInputDto.PedidoId)).ReturnsAsync((Pedido?)null);
            _mapperMock.Setup(m => m.Map<Pedido>(pedidoInputDto)).Returns(pedidoMapeado);
            _impostoCalculoServiceMock.Setup(i => i.CalcularImposto(50.00m)).Returns(10.00m);
            _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Pedido>())).ReturnsAsync(pedidoSalvo);

            var resultado = await _pedidoService.CriarPedidoAsync(pedidoInputDto);

            Assert.NotNull(resultado);
            Assert.Equal(PedidoStatus.Criado, resultado.Status);
            Assert.Equal(10.00m, resultado.Imposto);
            _repositoryMock.Verify(r => r.GetByPedidoIdAsync(pedidoInputDto.PedidoId), Times.Once);
            _mapperMock.Verify(m => m.Map<Pedido>(pedidoInputDto), Times.Once);
            _impostoCalculoServiceMock.Verify(i => i.CalcularImposto(50.00m), Times.Once);
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Pedido>()), Times.Once);
        }

        [Fact]
        public async Task CriarPedidoAsync_DeveLancarExcecaoQuandoPedidoJaExiste()
        {
            var pedidoInputDto = new PedidoInputDto
            {
                PedidoId = 1,
                ClienteId = 100,
                Itens = new List<ItemPedidoInputDto>
                {
                    new() { ProdutoId = 1, Quantidade = 2, Valor = 50.00m }
                }
            };

            var pedidoExistente = new Pedido { Id = Guid.NewGuid(), PedidoId = 1, ClienteId = 100 };

            _repositoryMock.Setup(r => r.GetByPedidoIdAsync(pedidoInputDto.PedidoId)).ReturnsAsync(pedidoExistente);

            var exception = await Assert.ThrowsAsync<ArgumentException>(() => _pedidoService.CriarPedidoAsync(pedidoInputDto));

            Assert.Contains("Já existe um pedido com o PedidoId: 1", exception.Message);
            _repositoryMock.Verify(r => r.GetByPedidoIdAsync(pedidoInputDto.PedidoId), Times.Once);
            _mapperMock.Verify(m => m.Map<Pedido>(It.IsAny<PedidoInputDto>()), Times.Never);
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Pedido>()), Times.Never);
        }

        [Fact]
        public async Task CriarPedidoAsync_ComTipoImposto_DeveCriarPedidoComSucesso()
        {
            var pedidoInputDto = new PedidoInputDto
            {
                PedidoId = 1,
                ClienteId = 100,
                Itens = new List<ItemPedidoInputDto>
                {
                    new() { ProdutoId = 1, Quantidade = 2, Valor = 50.00m }
                }
            };

            var tipoImposto = TipoImpostoCalculo.Simplificado;

            var pedidoMapeado = new Pedido
            {
                PedidoId = 1,
                ClienteId = 100,
                Itens = new List<ItemPedido>
                {
                    new() { ProdutoId = 1, Quantidade = 2, Valor = 50.00m }
                }
            };

            var pedidoSalvo = new Pedido
            {
                Id = Guid.NewGuid(),
                PedidoId = 1,
                ClienteId = 100,
                Itens = pedidoMapeado.Itens,
                Imposto = 5.00m,
                Status = PedidoStatus.Criado
            };

            _repositoryMock.Setup(r => r.GetByPedidoIdAsync(pedidoInputDto.PedidoId)).ReturnsAsync((Pedido?)null);
            _mapperMock.Setup(m => m.Map<Pedido>(pedidoInputDto)).Returns(pedidoMapeado);
            _impostoCalculoServiceMock.Setup(i => i.CalcularImposto(50.00m, tipoImposto)).Returns(5.00m);
            _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Pedido>())).ReturnsAsync(pedidoSalvo);

            var resultado = await _pedidoService.CriarPedidoAsync(pedidoInputDto, tipoImposto);

            Assert.NotNull(resultado);
            Assert.Equal(PedidoStatus.Criado, resultado.Status);
            Assert.Equal(5.00m, resultado.Imposto);
            _repositoryMock.Verify(r => r.GetByPedidoIdAsync(pedidoInputDto.PedidoId), Times.Once);
            _mapperMock.Verify(m => m.Map<Pedido>(pedidoInputDto), Times.Once);
            _impostoCalculoServiceMock.Verify(i => i.CalcularImposto(50.00m, tipoImposto), Times.Once);
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Pedido>()), Times.Once);
        }

        [Fact]
        public async Task CriarPedidoAsync_ComTipoImposto_DeveLancarExcecaoQuandoPedidoJaExiste()
        {
            var pedidoInputDto = new PedidoInputDto
            {
                PedidoId = 1,
                ClienteId = 100,
                Itens = new List<ItemPedidoInputDto>
                {
                    new() { ProdutoId = 1, Quantidade = 2, Valor = 50.00m }
                }
            };

            var tipoImposto = TipoImpostoCalculo.Simplificado;
            var pedidoExistente = new Pedido { Id = Guid.NewGuid(), PedidoId = 1, ClienteId = 100 };

            _repositoryMock.Setup(r => r.GetByPedidoIdAsync(pedidoInputDto.PedidoId)).ReturnsAsync(pedidoExistente);

            var exception = await Assert.ThrowsAsync<ArgumentException>(() => _pedidoService.CriarPedidoAsync(pedidoInputDto, tipoImposto));

            Assert.Contains("Já existe um pedido com o PedidoId: 1", exception.Message);
            _repositoryMock.Verify(r => r.GetByPedidoIdAsync(pedidoInputDto.PedidoId), Times.Once);
            _mapperMock.Verify(m => m.Map<Pedido>(It.IsAny<PedidoInputDto>()), Times.Never);
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Pedido>()), Times.Never);
        }

        [Fact]
        public async Task RemoverPedidoAsync_DeveRetornarTrueQuandoPedidoExiste()
        {
            var pedidoId = Guid.NewGuid();
            var pedidoExistente = new Pedido { Id = pedidoId, PedidoId = 1, ClienteId = 100 };

            _repositoryMock.Setup(r => r.GetByIdAsync(pedidoId)).ReturnsAsync(pedidoExistente);
            _repositoryMock.Setup(r => r.DeleteAsync(pedidoId)).Returns(Task.CompletedTask);

            var resultado = await _pedidoService.RemoverPedidoAsync(pedidoId);

            Assert.True(resultado);
            _repositoryMock.Verify(r => r.GetByIdAsync(pedidoId), Times.Once);
            _repositoryMock.Verify(r => r.DeleteAsync(pedidoId), Times.Once);
        }

        [Fact]
        public async Task RemoverPedidoAsync_DeveRetornarFalseQuandoPedidoNaoExiste()
        {
            var pedidoId = Guid.NewGuid();

            _repositoryMock.Setup(r => r.GetByIdAsync(pedidoId)).ReturnsAsync((Pedido?)null);

            var resultado = await _pedidoService.RemoverPedidoAsync(pedidoId);

            Assert.False(resultado);
            _repositoryMock.Verify(r => r.GetByIdAsync(pedidoId), Times.Once);
            _repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>()), Times.Never);
        }

        [Fact]
        public async Task CriarPedidoAsync_DeveCalcularImpostoCorretamenteComMultiplosItens()
        {
            var pedidoInputDto = new PedidoInputDto
            {
                PedidoId = 1,
                ClienteId = 100,
                Itens = new List<ItemPedidoInputDto>
                {
                    new() { ProdutoId = 1, Quantidade = 2, Valor = 50.00m },
                    new() { ProdutoId = 2, Quantidade = 1, Valor = 100.00m },
                    new() { ProdutoId = 3, Quantidade = 3, Valor = 25.00m }
                }
            };

            var pedidoMapeado = new Pedido
            {
                PedidoId = 1,
                ClienteId = 100,
                Itens = new List<ItemPedido>
                {
                    new() { ProdutoId = 1, Quantidade = 2, Valor = 50.00m },
                    new() { ProdutoId = 2, Quantidade = 1, Valor = 100.00m },
                    new() { ProdutoId = 3, Quantidade = 3, Valor = 25.00m }
                }
            };

            var valorTotalEsperado = 50.00m + 100.00m + 25.00m;
            var impostoCalculado = 22.50m;

            var pedidoSalvo = new Pedido
            {
                Id = Guid.NewGuid(),
                PedidoId = 1,
                ClienteId = 100,
                Itens = pedidoMapeado.Itens,
                Imposto = impostoCalculado,
                Status = PedidoStatus.Criado
            };

            _repositoryMock.Setup(r => r.GetByPedidoIdAsync(pedidoInputDto.PedidoId)).ReturnsAsync((Pedido?)null);
            _mapperMock.Setup(m => m.Map<Pedido>(pedidoInputDto)).Returns(pedidoMapeado);
            _impostoCalculoServiceMock.Setup(i => i.CalcularImposto(valorTotalEsperado)).Returns(impostoCalculado);
            _repositoryMock.Setup(r => r.AddAsync(It.IsAny<Pedido>())).ReturnsAsync(pedidoSalvo);

            var resultado = await _pedidoService.CriarPedidoAsync(pedidoInputDto);

            Assert.NotNull(resultado);
            Assert.Equal(impostoCalculado, resultado.Imposto);
            _impostoCalculoServiceMock.Verify(i => i.CalcularImposto(valorTotalEsperado), Times.Once);
        }
    }
}
