namespace Desafio.Infra.CrossCuting
{
    public class FeatureFlags
    {
        public const string SectionName = "FeatureFlags";
        
        public TipoImpostoCalculo TipoCalculoImposto { get; set; } = TipoImpostoCalculo.Vigente;
    }
}
