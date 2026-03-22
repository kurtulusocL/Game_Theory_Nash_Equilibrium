using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NashGame.Business.Services;
using NashGame.Business.Services.Abstract;
using NashGame.DataAccess.Context;
using NashGame.DataAccess.Repositories;
using NashGame.DataAccess.Repositories.Abstract;

namespace NashGame.Business.DependencyResolver
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddNashGameServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton(configuration);

            services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")), ServiceLifetime.Transient);

            services.AddTransient<IGameRepository, GameRepository>();
            services.AddTransient<IGameService, GameService>();

            return services;
        }
    }
}
