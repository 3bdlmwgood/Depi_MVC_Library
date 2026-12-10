using Library.BLL.Implemenations;
using Library.BLL.Interfaces;
using Library.BLL.Services;
using Library.DAL.Data;
using Library.DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Library.PL.Extensions;

public static class ApplicationServiceExtension
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddIdentity<ApplicationUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services.AddScoped<IBookRepository, BookRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IBookService, BookService>();

        services.AddAutoMapper(config =>
            config.AddMaps(Assembly.GetEntryAssembly()));

        return services;
    }
}