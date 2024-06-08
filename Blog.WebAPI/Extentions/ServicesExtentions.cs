using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Blog.Business.Contracts;
using Blog.Business.Services;
using Blog.Business.Services.Abstract;
using Blog.Business.Services.Concrete;
using Blog.DataAccess;
using Blog.DataAccess.Repositories;
using Blog.Entities.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Blog.WebAPI.Extentions
{
    public static class ServicesExtentions
    {
        public static void ConfigureSqlContext(this IServiceCollection services, 
            IConfiguration configuration) => services.AddDbContext<DataContext>(x =>
                x.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        public static void ConfigureRepositoryManager(this IServiceCollection services) 
        {
            services.AddScoped<IGenericRepository<Slider>, GenericRepository<Slider>>();
            services.AddScoped<IGenericRepository<Contact>, GenericRepository<Contact>>();
            services.AddScoped<IGenericRepository<Category>, GenericRepository<Category>>();
            services.AddScoped<IGenericRepository<About>, GenericRepository<About>>();
            services.AddScoped<IGenericRepository<Article>, GenericRepository<Article>>();
            services.AddScoped<IGenericRepository<Comment>, GenericRepository<Comment>>();
        }    

        public static void ConfigureServicesManager(this IServiceCollection services) 
        {
            services.AddTransient<IAuthService, AuthService>();
            services.AddScoped<IBaseService<Slider>, BaseService<Slider>>();
            services.AddScoped<IBaseService<Contact>, BaseService<Contact>>();
            services.AddScoped<IBaseService<Category>, BaseService<Category>>();
            services.AddScoped<IBaseService<About>, BaseService<About>>();
            services.AddScoped<IBaseService<Comment>, BaseService<Comment>>();
            services.AddScoped<IBaseService<Comment>, BaseService<Comment>>();
        }  

        public static void ConfigureLoggerService(this IServiceCollection services) 
            => services.AddSingleton<ILoggerService, LoggerManager>();     
    }
}