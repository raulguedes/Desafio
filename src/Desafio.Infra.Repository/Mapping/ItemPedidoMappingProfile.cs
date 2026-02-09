using AutoMapper;
using Desafio.Domain.Dto;
using Desafio.Infra.Data.Entities;

namespace Desafio.Infra.Repository.Mapping
{
    public class ItemPedidoMappingProfile : Profile
    {
        public ItemPedidoMappingProfile()
        {
            CreateMap<ItemPedidoInputDto, ItemPedido>();
        }
    }
}
