using SistemadeNotas.Services;

namespace SistemadeNotas.Extensions
{
    // Essa classe foi feita por IA
    public static class DependencyInjection
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IAlunoService, AlunoService>();
            // futuros services aqui 👇
            // services.AddScoped<IOutraCoisaService, OutraCoisaService>();

            return services;
        }
    }
}
