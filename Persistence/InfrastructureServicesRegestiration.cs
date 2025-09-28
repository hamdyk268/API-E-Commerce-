using Domain.Contracts;
using Domain.Models.IDentityModuLes;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistence.Data;
using Persistence.IDentitieS;
using Persistence.Reposotries;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence
{
    public static class InfrastructureServicesRegestiration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection Services,IConfiguration Configuration)
        {
            Services.AddDbContext<StoreDbContext>(options =>
            {
                var connectionstring = Configuration.GetConnectionString("DefaultConnection");
                options.UseSqlServer(connectionstring);
            });
            Services.AddScoped<IDataSeeding, DataSeeding>(); //regester 
            Services.AddScoped<IUnitOfWork, UnitOfWork>(); //regester service
            Services.AddScoped<IBasketRepository, BasketRepository>();
            Services.AddSingleton<IConnectionMultiplexer>((_) =>
            {
               return ConnectionMultiplexer.Connect(Configuration.GetConnectionString("RedisConnection"));
            });
            Services.AddDbContext<StoreIdentityDbcontext>(options =>
            {
                var connectionstring = Configuration.GetConnectionString("IdentityConnection");
                options.UseSqlServer(connectionstring);
            });
            Services.AddIdentityCore<ApplicationUser>(options =>
            {
               // options.User.
            })
                   .AddRoles<IdentityRole>()
                   .AddEntityFrameworkStores<StoreIdentityDbcontext>();
            return Services;
        }
    }
}
