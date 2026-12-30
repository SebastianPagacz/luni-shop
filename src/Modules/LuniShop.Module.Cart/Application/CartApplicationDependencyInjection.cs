using FluentValidation;
using LuniShop.Module.Cart.Application.Carts.Commands;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace LuniShop.Module.Cart.Application;

public static class CartApplicationDependencyInjection
{
    public static IServiceCollection AddMediator(this IServiceCollection services)
    {
        services.Scan(scan =>
            scan.FromAssemblyOf<CreateCartCommand>()
                .AddClasses(x =>
                    x.AssignableTo(typeof(ICommandHandler<,>)))
                    .AsImplementedInterfaces()
                    .WithScopedLifetime()
                .AddClasses(x =>
                    x.AssignableTo(typeof(ICommandHandler<>)))
                    .AsImplementedInterfaces()
                    .WithScopedLifetime()
                .AddClasses(x =>
                    x.AssignableTo(typeof(IQueryHandler<,>)))
                    .AsImplementedInterfaces()
                    .WithScopedLifetime());

        return services;
    }

    public static IServiceCollection AddValidators(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(CartApplicationDependencyInjection).Assembly);
        
        return services;
    }
}
