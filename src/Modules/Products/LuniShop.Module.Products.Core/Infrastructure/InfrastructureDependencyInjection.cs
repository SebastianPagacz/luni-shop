using LuniShop.Module.Products.Core.Application.Services;
using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Domain.Repository;
using LuniShop.Module.Products.Core.Infrastructure.Context;
using LuniShop.Module.Products.Core.Infrastructure.Implementations;
using LuniShop.Module.Products.Core.Infrastructure.Implementations.Contracts;
using LuniShop.Module.Products.Core.Infrastructure.Implementations.QueryServices;
using LuniShop.Shared.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Products.Contracts.Abstractions;

namespace LuniShop.Module.Products.Core.Infrastructure;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddDbContext(this IServiceCollection services, string databaseConnectionString)
    {
        if (string.IsNullOrWhiteSpace(databaseConnectionString))
        {
            throw new ArgumentException("Internal Server Error");
        }

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(databaseConnectionString));

        return services;
    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IRepository<Product>, ProductRepository>(); // TODO: Might change it to Scoped
        services.AddScoped<ICategoryRepository, CategoryRepository>();

        return services;
    }

    public static IServiceCollection AddQueryServices(this IServiceCollection services)
    {
        services.AddScoped<IProductQueryService, ProductQueryService>();
        services.AddScoped<ICategoryQueryService, CategoryQueryService>();

        return services;
    }

    public static IServiceCollection AddContracts(this IServiceCollection services)
    {
        services.AddScoped<IProductCatalog, ProductCatalog>();

        return services;
    }
}
