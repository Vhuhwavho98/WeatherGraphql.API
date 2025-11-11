using GraphQLDemo.API.Data;

using GraphQLDemo.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GraphQLDemo.API.Services
{
    public static class ApplicationServices
    {

        public static IServiceCollection ConfigureServices(this IServiceCollection services, IConfiguration config)
        {
          
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("DefaultConnection"))
            );

       
            services
                .AddGraphQLServer()
                .AddQueryType<Query>();  
                
            services.AddHttpClient("open-meteo");
            services.AddMemoryCache();
            services.AddSingleton<IGeocodingService, OpenMeteoGeocodingService>();
            services.AddSingleton<IForecastService,ForecastService>();
            services.AddSingleton<IActivityService, ActivityService>();
            return services;
        }
    }
}
