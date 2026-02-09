using Desafio.Domain.Factory;
using Desafio.Domain.Interface.Factory;
using Desafio.Domain.Interface.Repository;
using Desafio.Domain.Interface.Service;
using Desafio.Domain.Service;
using Desafio.Infra.CrossCuting;
using Desafio.Infra.Repository;
using Desafio.Infra.Repository.Mapping;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Desafio.Infra.IoC
{
    public static class NativeInjectorBootStrapper
    {
        public static void RegisterServices(this IServiceCollection services, IConfiguration configuration)
        {
            RegisterConfiguration(services, configuration);
            RegisterDomainServices(services);
            RegisterInfrastructure(services);
            RegisterStrategies(services, configuration);
            AddAutoMapperConfiguration(services);
        }

        private static void RegisterConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<FeatureFlags>(configuration.GetSection(FeatureFlags.SectionName));
        }

        private static void RegisterDomainServices(this IServiceCollection services)
        {
            services.AddScoped<IPedidoService, PedidoService>();
            services.AddScoped<IImpostoCalculoService, ImpostoCalculoService>();
        }

        private static void RegisterInfrastructure(this IServiceCollection services)
        {
            services.AddTransient<IPedidoRepository, PedidoRepository>();
        }

        private static void RegisterStrategies(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddTransient<ImpostoVigenteFactory>();
            services.AddTransient<ImpostoReformaTributariaFactory>();
            services.AddTransient<ImpostoProgressivoFactory>();
            services.AddTransient<ImpostoSimplificadoFactory>();

            services.AddTransient<IEnumerable<IImpostoCalculoFactory>>(provider =>
            [
                provider.GetRequiredService<ImpostoVigenteFactory>(),
                provider.GetRequiredService<ImpostoReformaTributariaFactory>(),
                provider.GetRequiredService<ImpostoProgressivoFactory>(),
                provider.GetRequiredService<ImpostoSimplificadoFactory>()
            ]);

            var featureFlags = configuration.GetSection(FeatureFlags.SectionName).Get<FeatureFlags>() ?? new FeatureFlags();

            services.AddTransient<IImpostoCalculoFactory>(provider =>
            {
                return featureFlags.TipoCalculoImposto switch
                {
                    TipoImpostoCalculo.Vigente => provider.GetRequiredService<ImpostoVigenteFactory>(),
                    TipoImpostoCalculo.ReformaTributaria => provider.GetRequiredService<ImpostoReformaTributariaFactory>(),
                    TipoImpostoCalculo.Progressivo => provider.GetRequiredService<ImpostoProgressivoFactory>(),
                    TipoImpostoCalculo.Simplificado => provider.GetRequiredService<ImpostoSimplificadoFactory>(),
                    _ => provider.GetRequiredService<ImpostoVigenteFactory>()
                };
            });
        }

        private static void AddAutoMapperConfiguration(this IServiceCollection services)
        {
            services.AddAutoMapper(typeof(PedidoMappingProfile));
            services.AddAutoMapper(typeof(ItemPedidoMappingProfile));
        }
    }
}
