using Ecom.Core.interfaces;
using Ecom.Core.Serviecs;
using Ecom.Infrastructure.Data;
using Ecom.Infrastructure.Repositries;
using Ecom.Infrastructure.Repositries.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;

namespace Ecom.Infrastructure
{
    public static class InfrastructureRegistration
    //static because we don't need to create an instance of this class, we just want to call the method AddInfrastructureServices
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services , IConfiguration config)
        {
         services.AddScoped(typeof(IGenericRepstiry<>), typeof(GenericRepstiry<>));
         //services.AddScoped<ICatergoryRepostiry, CatergoryRepostiry>();
         //services.AddScoped<IProductRepostiry, ProductRepostiry>();
         //services.AddScoped<IphotoRepostiry, PhotoRepostiry>();

            services.AddScoped<IUnitofWork, UintofWork>();

            services.AddSingleton<IImagesManagmentService, ImagesManagmentService>();
            services.AddSingleton<IFileProvider>(new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(),"wwwroot")));
        
        services.AddDbContext<AppDbContext>(options =>
            {
                options.UseSqlServer(config.GetConnectionString("DefaultConnection"));
            });

            return services;
        }
    }
}
