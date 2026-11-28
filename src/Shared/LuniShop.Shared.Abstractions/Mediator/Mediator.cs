using System.Reflection;
using LuniShop.Shared.Abstractions.Mediator.Commands;
using LuniShop.Shared.Abstractions.Mediator.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace LuniShop.Shared.Abstractions.Mediator;

public class Mediator : IMediatorDispatcher
{
    private IServiceProvider _serviceProvider;
    public Mediator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<TResult> SendAsync<TResult>(IQuery<TResult> query, CancellationToken ct = default)
    {
        // W ten sposob zdobywam typ handlera, handlerType to zmienna typu `Type` ja wiem ze obiekt,
        // ktorego szukam jest IQueryHandlerem - nie wiem co dokladnie podstawie za generyczne TQuery TResponse wiec wstawaim `<,>` MakeGenericType()
        //  na podstawie podanych przeze mnie typow query i resulta tworzy typ a za generyki podstawia to co akurat zostalo wywolane
        Type handlerType = typeof(IQueryHandler<,>).MakeGenericType(query.GetType(), typeof(TResult));

        // GetRequiredService zwraca object, pomimo tego ze w runtime tutaj jest moj typ queryHandler. Object udstoenia
        // tylko swoje metody stad kod, ktory znajduje sie ponizej.
        Object handler = _serviceProvider.GetRequiredService(handlerType);
        // Tworzy metode oraz daje dostep do jej metadanych (tego co zwraca,
        // argumentow funkcji), mozna zbadac propy i funckje MethodInfo
        MethodInfo method = handlerType.GetMethod(nameof(IQueryHandler<,>.HandleAsync))!;

        // Wywoluje metode z MethodInfo, podaje handler poniwaz MethodInfo nie jest powiazane z zadna konkretna instancja
        // Invoke zwraca Object? wiec trzeba go rzutowac na Task<TResult> aby kod sie kompilowal
        return await (Task<TResult>)method.Invoke(handler, [query, ct])!;
    }

    public async Task<TResult> SendAsync<TResult>(ICommand<TResult> command, CancellationToken ct = default)
    {
        var handlerType = typeof(ICommandHandler<,>).MakeGenericType(command.GetType(), typeof(TResult));

        var handler = _serviceProvider.GetRequiredService(handlerType);

        var method = handlerType.GetMethod(nameof(ICommandHandler<,>.HandleAsync))!;

        return await (Task<TResult>)method.Invoke(handler, [command, ct])!;
    }

    public async Task SendAsync(ICommand command, CancellationToken ct = default)
    {
        var handlerType = typeof(ICommandHandler<>).MakeGenericType(command.GetType());

        var hanlder = _serviceProvider.GetRequiredService(handlerType);

        var method = handlerType.GetMethod(nameof(ICommandHandler<>.HandleAsync))!;

        await (Task)method.Invoke(handlerType, [command, ct])!;
    }
}
