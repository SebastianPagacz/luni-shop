using LuniShop.Module.Cart.Domain.Models;
using LuniShop.Module.Cart.Infrastructure.context;
using LuniShop.Module.Cart.Infrastructure.Repository;
using LuniShop.Shared.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LuniShop.Module.Cart.Infrastructure;

public static class CartInfraDependencyInjection
{
    public static IServiceCollection AddDbContext(this IServiceCollection services, string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Internal Server Error.");
        }

        services.AddDbContext<CartDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }

    public static IServiceCollection AddRepository(this IServiceCollection services)
    {
        services.AddScoped<IRepository<ShoppingCart>, CartRepository>();
        return services;
    }
}
