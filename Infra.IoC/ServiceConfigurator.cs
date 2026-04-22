using Microsoft.Extensions.DependencyInjection;
using WorkerService;

namespace Infra.IoC
{
    public static class ServiceConfigurator
    {
        public static void RegistrarServico(this IServiceCollection services)
        {
            services.AddSingleton<Worker>();
        }
    }
}
