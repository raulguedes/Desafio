using AutoMapper;
using Desafio.Domain.Dto;
using Desafio.Domain.Interface.Repository;
using Desafio.Domain.Interface.Service;
using Desafio.Infra.CrossCuting;
using Desafio.Infra.Data.Entities;

namespace Desafio.Domain.Service
{
    public class PedidoService : IPedidoService
    {
        private readonly IMapper _mapper;
        private readonly IPedidoRepository _repository;
        private readonly IImpostoCalculoService _impostoCalculoService;

        public PedidoService(IMapper mapper, IPedidoRepository repository, IImpostoCalculoService impostoCalculoService)
        {
            _mapper = mapper;
            _repository = repository;
            _impostoCalculoService = impostoCalculoService;
        }

        public Task<List<Pedido>> ListarPedidosAsync() => _repository.GetAllAsync();

        public Task<List<Pedido>> ListarPedidosPorStatusAsync(PedidoStatus status) => _repository.GetByStatusAsync(status);

        public Task<Pedido?> ObterPedidoAsync(Guid id) => _repository.GetByIdAsync(id);

        public async Task<Pedido> CriarPedidoAsync(PedidoInputDto pedidoDto)
        {
            var pedidoExistente = await _repository.GetByPedidoIdAsync(pedidoDto.PedidoId);
            if (pedidoExistente != null)
                throw new ArgumentException($"Já existe um pedido com o PedidoId: {pedidoDto.PedidoId}");

            Pedido pedido = _mapper.Map<Pedido>(pedidoDto);

            decimal valorTotalItens = pedido.Itens.Sum(item => item.Valor);
            pedido.Imposto = _impostoCalculoService.CalcularImposto(valorTotalItens);
            pedido.Status = PedidoStatus.Criado;

            return await _repository.AddAsync(pedido);
        }

        public async Task<Pedido> CriarPedidoAsync(PedidoInputDto pedidoDto, TipoImpostoCalculo tipoImposto)
        {
            var pedidoExistente = await _repository.GetByPedidoIdAsync(pedidoDto.PedidoId);
            if (pedidoExistente != null)
                throw new ArgumentException($"Já existe um pedido com o PedidoId: {pedidoDto.PedidoId}");

            Pedido pedido = _mapper.Map<Pedido>(pedidoDto);

            decimal valorTotalItens = pedido.Itens.Sum(item => item.Valor);
            pedido.Imposto = _impostoCalculoService.CalcularImposto(valorTotalItens, tipoImposto);
            pedido.Status = PedidoStatus.Criado;

            return await _repository.AddAsync(pedido);
        }

        public async Task<bool> RemoverPedidoAsync(Guid id)
        {
            var existente = await _repository.GetByIdAsync(id);
            if (existente == null) return false;

            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
