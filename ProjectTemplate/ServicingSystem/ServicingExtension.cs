using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ServicingSystem.BLL;
using ServicingSystem.DAL;

namespace ServicingSystem
{
    public static class ServicingExtensions
    {
        public static void ServicingDependencies(this IServiceCollection services,
            Action<DbContextOptionsBuilder> options)
        {

            services.AddDbContext<eBike2025CleanContext>(options);

            services.AddTransient<ServicingService>((ServiceProvider) =>
            {

                var context = ServiceProvider.GetService<eBike2025CleanContext>();

                return new ServicingService(context);
            });
        }

    }
}
