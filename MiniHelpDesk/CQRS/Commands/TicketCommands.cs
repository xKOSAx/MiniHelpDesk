
using MiniHelpDesk.Models;

namespace MiniHelpDesk.CQRS.Commands;

/*
klasa: AddTicketCommand

opis:
Przechowuje dane potrzebne do dodania zgłoszenia.

pola / właściwości:
Ticket, Ticket, zgłoszenie do dodania
*/
public record AddTicketCommand(Ticket Ticket);

/*
klasa: DeleteTicketCommand

opis:
Przechowuje identyfikator zgłoszenia do usunięcia.

pola / właściwości:
Id, Guid, identyfikator zgłoszenia
*/
public record DeleteTicketCommand(Guid Id);

/*
klasa: UpdateTicketCommand

opis:
Przechowuje dane zgłoszenia do edycji.

pola / właściwości:
Ticket, Ticket, zgłoszenie z nowymi danymi
*/
public record UpdateTicketCommand(Ticket Ticket);

/*
klasa: ChangeStatusCommand

opis:
Przechowuje dane dotyczące zmiany statusu zgłoszenia.

pola / właściwości:
Id, Guid, identyfikator zgłoszenia
Status, string, nowy status
*/
public record ChangeStatusCommand(Guid Id, string Status);
