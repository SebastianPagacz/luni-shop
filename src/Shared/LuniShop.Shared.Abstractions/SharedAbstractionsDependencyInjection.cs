using System;
using LuniShop.Shared.Abstractions.Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace LuniShop.Shared.Abstractions;

public static class SharedAbstractionsDependencyInjection
{
    public static IServiceCollection RegisterSharedAbstractions(this IServiceCollection services)
    {
        services.AddScoped<IMediatorDispatcher, Mediator.Mediator>();

        return services;
    }
}
