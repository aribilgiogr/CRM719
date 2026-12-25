using Microsoft.Extensions.DependencyInjection;
using Utilities.Data.Repositories;
using Utilities.Data.UnitOfWorks;

namespace Utilities.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddUnitOfWork(this IServiceCollection services)
        {
            services.AddScoped(typeof(IUnitOfWork<>), typeof(UnitOfWork<>));
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

            return services;
        }
    }
}
