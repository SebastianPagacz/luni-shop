using Microsoft.Extensions.DependencyInjection;
using LuniShop.Module.Products.Core.Domain.Models;
using LuniShop.Module.Products.Core.Application.Products.Queries;
using LuniShop.Module.Products.Core.Application.Products.Commands;
using LuniShop.Shared.Abstractions.Results;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Mediator.Queries;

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
                    .WithScopedLifetime());

        // Zostawiam FMI - jezeli konfiguracja Scrutora u gory jest poprawna to nie musze rejestrowac serwisow pojedynczo
        // services.AddTransient<ICommandHandler<CreateProductCommand, Result<Product>>, CreateProductHandler>();
        // services.AddTransient<IQueryHandler<GetProductsQuery, PagedResult<Product>>, GetProductsHandler>();

        return services;
    }
}
