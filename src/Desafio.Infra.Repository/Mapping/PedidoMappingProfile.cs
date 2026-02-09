using AutoMapper;
using Desafio.Domain.Dto;
using Desafio.Infra.Data.Entities;

namespace Desafio.Infra.Repository.Mapping
{
    public class PedidoMappingProfile : Profile
    {
        public PedidoMappingProfile()
        {
            CreateMap<PedidoInputDto, Pedido>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Imposto, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.DataCriacao, opt => opt.Ignore());
        }
    }
}
