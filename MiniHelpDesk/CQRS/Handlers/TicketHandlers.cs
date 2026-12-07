
using MiniHelpDesk.CQRS.Commands;
using MiniHelpDesk.CQRS.Queries;
using MiniHelpDesk.Data;
using MiniHelpDesk.Models;
using MiniHelpDesk.Validation;

namespace MiniHelpDesk.CQRS.Handlers;

/*
klasa: TicketHandlers

opis:
Obsługuje komendy dodawania, usuwania, edycji i zmiany statusu
oraz zapytania o zgłoszenia.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
_validator, TicketValidator, walidator danych zgłoszenia
*/

public class TicketHandlers
{
    private readonly ITicketRepository _repository;
    private readonly TicketValidator _validator;

    public TicketHandlers(
        ITicketRepository repository,
        TicketValidator validator)
    {
        _repository = repository;
        _validator = validator;
    }

    /*
    funkcja: Add

    opis:
    Waliduje i dodaje nowe zgłoszenie.

    parametry:
    command, AddTicketCommand, komenda dodania zgłoszenia

    zwraca:
    Task, zakończenie operacji
    */
    public Task Add(AddTicketCommand command)
    {
        var ticket = command.Ticket;

        var errors = _validator.Validate(
            ticket.Name,
            ticket.Description,
            ticket.Priority);

        if (errors.Count > 0)
            throw new ArgumentException(string.Join("\n", errors.Values));

        ticket.Name = ticket.Name.Trim();
        ticket.Description = ticket.Description.Trim();
        ticket.Status = "Nowe";

        _repository.Add(ticket);

        return Task.CompletedTask;
    }

    /*
    funkcja: Delete

    opis:
    Usuwa wskazane zgłoszenie.

    parametry:
    command, DeleteTicketCommand, komenda usunięcia

    zwraca:
    Task, zakończenie operacji
    */
    public Task Delete(DeleteTicketCommand command)
    {
        _repository.Delete(command.Id);
        return Task.CompletedTask;
    }

    /*
    funkcja: Update

    opis:
    Waliduje i aktualizuje istniejące zgłoszenie.

    parametry:
    command, UpdateTicketCommand, komenda edycji

    zwraca:
    Task, zakończenie operacji
    */
    public Task Update(UpdateTicketCommand command)
    {
        var ticket = command.Ticket;

        var errors = _validator.Validate(
            ticket.Name,
            ticket.Description,
            ticket.Priority);

        if (errors.Count > 0)
            throw new ArgumentException(string.Join("\n", errors.Values));

        ticket.Name = ticket.Name.Trim();
        ticket.Description = ticket.Description.Trim();

        _repository.Update(ticket);

        return Task.CompletedTask;
    }

    /*
    funkcja: ChangeStatus

    opis:
    Zmienia status zgłoszenia.

    parametry:
    command, ChangeStatusCommand, komenda zmiany statusu

    zwraca:
    Task, zakończenie operacji
    */
    public Task ChangeStatus(ChangeStatusCommand command)
    {
        if (!new[] { "Nowe", "W trakcie", "Zamknięte" }
            .Contains(command.Status))
            throw new ArgumentException("Nieprawidłowy status.");

        var ticket = _repository.FindById(command.Id);

        if (ticket != null)
            ticket.Status = command.Status;

        return Task.CompletedTask;
    }

    /*
    funkcja: GetTickets

    opis:
    Pobiera listę wszystkich zgłoszeń.

    parametry:
    query, GetTicketsQuery, zapytanie o zgłoszenia

    zwraca:
    IEnumerable<Ticket>, lista zgłoszeń
    */
    public IEnumerable<Ticket> GetTickets(GetTicketsQuery query)
    {
        return _repository.GetAll();
    }
}
