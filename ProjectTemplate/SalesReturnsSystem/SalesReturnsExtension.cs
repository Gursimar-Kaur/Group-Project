using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SalesReturnsSystem.DAL;
using SalesReturnsSystem.BLL;

namespace SalesReturnsSystem
{
    public static class SalesReturnsExtension
    {
        // This is an extension method that extends the IServiceCollection interface.
        // It is typically used in ASP.NET Core applications to configure and register services.
        public static void AddBackendDependencies(this IServiceCollection services,
            Action<DbContextOptionsBuilder> options)
        {
            services.AddDbContext<eBike2025Context>(options);

            //  adding service
            //  using .AddTransient<t>(...)
            //  SalesReturnsService
            services.AddTransient<SalesReturnsService>((ServiceProvider) =>
            {
                //  Retrieve an instance of eBike2025Context from the service provider.
                var context = ServiceProvider.GetService<eBike2025Context>();

                // Create a new instance of SalesReturnsService
                return new SalesReturnsService(context);
            });
        }
    }
}
