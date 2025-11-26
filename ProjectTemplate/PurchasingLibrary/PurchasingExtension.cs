using PurchasingSystem.BLL;
using PurchasingSystem.DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PurchasingSystem
{
    public static class PurchasingExtension
    {
        public static void PurchasingDependencies(this IServiceCollection services, Action<DbContextOptionsBuilder> options)
        {
            services.AddDbContext<PurchasingContext>(options);

            services.AddTransient<PurchasingService>((ServiceProvider) =>
            {
                //  Retrieve an instance of PurchasingContext from the service provider.
                var context = ServiceProvider.GetService<PurchasingContext>();

                // Create a new instance of PurchasingService,
                //   passing the PurchasingContext instance as a parameter.
                return new PurchasingService(context);
            });
        }
    }
}
