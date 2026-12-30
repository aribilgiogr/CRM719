using Business.Services;
using Core.Abstracts.IServices;
using Core.Concretes.Entities;
using Data.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Utilities.Extensions;

namespace Business
{
    public static class IOC
    {
        public static IServiceCollection AddBusiness(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppDb>(options => options.UseSqlite(configuration.GetConnectionString("data")));

            services.AddIdentity<User, UserRole>()
                    .AddEntityFrameworkStores<AppDb>()
                    .AddDefaultTokenProviders();

            services.AddUnitOfWork();
            services.AddEmailSender(configuration);
            services.AddScoped<IAuthService, AuthService>();

            return services;
        }
    }
}
