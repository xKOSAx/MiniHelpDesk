
namespace MiniHelpDesk.CQRS;

/*
klasa: CommandBus

opis:
Oddziela wysyłanie komend zmieniających dane od zapytań
odczytujących dane.

pola / właściwości:
_handlers, Dictionary<Type, Func<object, Task>>, handlery komend
_queryHandlers, Dictionary<Type, Func<object, object>>, handlery zapytań
*/

public class CommandBus
{
    private readonly Dictionary<Type, Func<object, Task>> _handlers = new();
    private readonly Dictionary<Type, Func<object, object>> _queryHandlers = new();

    /*
    funkcja: Register

    opis:
    Rejestruje handler obsługujący określony typ komendy.

    parametry:
    handler, Func<TCommand, Task>, funkcja obsługująca komendę

    zwraca:
    void, nic nie zwraca
    */
    public void Register<TCommand>(Func<TCommand, Task> handler)
        where TCommand : notnull
    {
        _handlers[typeof(TCommand)] =
            command => handler((TCommand)command);
    }

    /*
    funkcja: Send

    opis:
    Wysyła komendę do odpowiedniego handlera.

    parametry:
    command, TCommand, wysyłana komenda

    zwraca:
    Task, zadanie wykonania komendy
    */
    public Task Send<TCommand>(TCommand command)
        where TCommand : notnull
    {
        if (!_handlers.TryGetValue(typeof(TCommand), out var handler))
            throw new InvalidOperationException("Brak handlera komendy.");

        return handler(command);
    }

    /*
    funkcja: RegisterQuery

    opis:
    Rejestruje handler obsługujący zapytanie.

    parametry:
    handler, Func<TQuery, TResult>, funkcja obsługująca zapytanie

    zwraca:
    void, nic nie zwraca
    */
    public void RegisterQuery<TQuery, TResult>(
        Func<TQuery, TResult> handler)
        where TQuery : notnull
    {
        _queryHandlers[typeof(TQuery)] =
            query => handler((TQuery)query)!;
    }

    /*
    funkcja: Ask

    opis:
    Wysyła zapytanie i zwraca wynik jego obsługi.

    parametry:
    query, TQuery, zapytanie do wykonania

    zwraca:
    TResult, wynik zapytania
    */
    public TResult Ask<TQuery, TResult>(TQuery query)
        where TQuery : notnull
    {
        if (!_queryHandlers.TryGetValue(typeof(TQuery), out var handler))
            throw new InvalidOperationException("Brak handlera zapytania.");

        return (TResult)handler(query);
    }
}
