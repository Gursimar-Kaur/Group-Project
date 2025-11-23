using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ReceivingSystem.DAL;
using ReceivingSystem.BLL;

namespace ReceivingSystem
{
    public static class ReceivingExtensions
    {
        public static void AddReceivingDependencies(this IServiceCollection services,
            Action<DbContextOptionsBuilder> options)
        {
            
            services.AddDbContext<eBike_2025CleanContext>(options);

            services.AddTransient<ReceivingService>((ServiceProvider) =>
            {

                var context = ServiceProvider.GetService<eBike_2025CleanContext>();

                return new ReceivingService(context);
            });
        }

    }
}
