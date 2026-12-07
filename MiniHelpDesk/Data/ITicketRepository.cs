
using MiniHelpDesk.Models;

namespace MiniHelpDesk.Data;

/*
klasa: ITicketRepository

opis:
Definiuje operacje dostępu do zgłoszeń.

pola / właściwości:
brak
*/

public interface ITicketRepository
{
    /*
    funkcja: GetAll

    opis:
    Pobiera wszystkie zgłoszenia.

    parametry:
    brak

    zwraca:
    IEnumerable<Ticket>, kolekcja zgłoszeń
    */
    IEnumerable<Ticket> GetAll();

    /*
    funkcja: Add

    opis:
    Dodaje zgłoszenie do repozytorium.

    parametry:
    ticket, Ticket, dodawane zgłoszenie

    zwraca:
    void, nic nie zwraca
    */
    void Add(Ticket ticket);

    /*
    funkcja: Delete

    opis:
    Usuwa zgłoszenie na podstawie identyfikatora.

    parametry:
    id, Guid, identyfikator zgłoszenia

    zwraca:
    void, nic nie zwraca
    */
    void Delete(Guid id);

    /*
    funkcja: Update

    opis:
    Aktualizuje istniejące zgłoszenie.

    parametry:
    ticket, Ticket, zgłoszenie z nowymi danymi

    zwraca:
    void, nic nie zwraca
    */
    void Update(Ticket ticket);

    /*
    funkcja: FindById

    opis:
    Wyszukuje zgłoszenie według identyfikatora.

    parametry:
    id, Guid, identyfikator zgłoszenia

    zwraca:
    Ticket?, znalezione zgłoszenie lub null
    */
    Ticket? FindById(Guid id);
}
