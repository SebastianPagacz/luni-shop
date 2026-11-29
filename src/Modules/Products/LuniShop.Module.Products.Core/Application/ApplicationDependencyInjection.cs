using Microsoft.Extensions.DependencyInjection;
using LuniShop.Module.Products.Core.Application.Products.Commands;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Shared.Abstractions.Results;
using LuniShop.Module.Products.Core.Application.Products.Queries;

namespace LuniShop.Module.Products.Core.Application;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddMediator(this IServiceCollection services)
    {
        services.Scan(scan =>
            scan.FromAssemblyOf<CreateProductHandler>()
                .AddClasses(x =>
                    x.AssignableTo(typeof(IQueryHandler<,>)))
                    .AsImplementedInterfaces()
                    .WithScopedLifetime()
                .AddClasses(x =>
                    x.AssignableTo(typeof(ICommandHandler<,>)))
                    .AsImplementedInterfaces()
                    .WithScopedLifetime()
                .AddClasses(x =>
                    x.AssignableTo(typeof(ICommandHandler<>)))
                    .AsImplementedInterfaces()
                    .WithScopedLifetime());

        // Zostawiam FMI - dzieki scrutorowi rejestracja przebiega automatycznie wedlug assembly. 
        // // services.AddScoped<ICommandHandler<CreateProductCommand, Result<Product>>, CreateProductHandler>();
        // services.AddScoped<IQueryHandler<GetProductsQuery, PagedResult<Product>>, GetProductsHandler>();

        return services;
    }
}
