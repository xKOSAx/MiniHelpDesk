
using MiniHelpDesk.Models;

namespace MiniHelpDesk.Data;

/*
klasa: TicketRepository

opis:
Przechowuje zgłoszenia w pamięci i udostępnia operacje CRUD.

pola / właściwości:
_tickets, List<Ticket>, lista przechowywanych zgłoszeń
*/

public class TicketRepository : ITicketRepository
{
    private readonly List<Ticket> _tickets = new();

    /*
    funkcja: GetAll

    opis:
    Zwraca wszystkie zgłoszenia.

    parametry:
    brak

    zwraca:
    IEnumerable<Ticket>, lista zgłoszeń
    */
    public IEnumerable<Ticket> GetAll()
    {
        return _tickets.ToList();
    }

    /*
    funkcja: Add

    opis:
    Dodaje nowe zgłoszenie do listy.

    parametry:
    ticket, Ticket, dodawane zgłoszenie

    zwraca:
    void, nic nie zwraca
    */
    public void Add(Ticket ticket)
    {
        _tickets.Add(ticket);
    }

    /*
    funkcja: Delete

    opis:
    Usuwa zgłoszenie o podanym identyfikatorze.

    parametry:
    id, Guid, identyfikator zgłoszenia

    zwraca:
    void, nic nie zwraca
    */
    public void Delete(Guid id)
    {
        var ticket = FindById(id);

        if (ticket != null)
            _tickets.Remove(ticket);
    }

    /*
    funkcja: Update

    opis:
    Aktualizuje dane istniejącego zgłoszenia.

    parametry:
    ticket, Ticket, zgłoszenie z nowymi danymi

    zwraca:
    void, nic nie zwraca
    */
    public void Update(Ticket ticket)
    {
        var existing = FindById(ticket.Id);

        if (existing == null)
            return;

        existing.Name = ticket.Name;
        existing.Description = ticket.Description;
        existing.Priority = ticket.Priority;
        existing.Status = ticket.Status;
    }

    /*
    funkcja: FindById

    opis:
    Wyszukuje zgłoszenie po identyfikatorze.

    parametry:
    id, Guid, identyfikator zgłoszenia

    zwraca:
    Ticket?, znalezione zgłoszenie lub null
    */
    public Ticket? FindById(Guid id)
    {
        return _tickets.FirstOrDefault(t => t.Id == id);
    }
}
