using Desafio.Infra.CrossCuting;

namespace Desafio.Domain.Interface.Factory
{
    public interface IImpostoCalculoFactory
    {
        decimal Calcular(decimal valorTotalItens);
        TipoImpostoCalculo Tipo { get; }
    }
}
