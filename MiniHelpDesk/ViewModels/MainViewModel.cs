
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MiniHelpDesk.Models;
using MiniHelpDesk.Data;
using MiniHelpDesk.Validation;
using MiniHelpDesk.CQRS;
using MiniHelpDesk.CQRS.Commands;
using MiniHelpDesk.CQRS.Queries;
using MiniHelpDesk.CQRS.Handlers;

namespace MiniHelpDesk.ViewModels;

/*
klasa: MainViewModel

opis:
Zarządza danymi formularza, listą zgłoszeń, walidacją
oraz operacjami dostępnymi w interfejsie aplikacji.

pola / właściwości:
Tickets, ObservableCollection<Ticket>, lista zgłoszeń
Name, string, nazwa wpisywanego zgłoszenia
Description, string, opis wpisywanego zgłoszenia
Priority, string, priorytet zgłoszenia
SelectedStatus, string, wybrany status
SelectedTicket, Ticket, aktualnie wybrane zgłoszenie
NameError, string, komunikat błędu nazwy
DescriptionError, string, komunikat błędu opisu
PriorityError, string, komunikat błędu priorytetu
TotalTickets, int, liczba wszystkich zgłoszeń
OpenTickets, int, liczba niezakończonych zgłoszeń
IsEditing, bool, informacja o edycji zgłoszenia
*/

public class MainViewModel : INotifyPropertyChanged
{
    private readonly CommandBus _bus;
    private readonly TicketValidator _validator;

    private string _name = "";
    private string _description = "";
    private string _priority = "";
    private string _selectedStatus = "Nowe";
    private Ticket? _selectedTicket;

    private string _nameError = "";
    private string _descriptionError = "";
    private string _priorityError = "";

    private int _totalTickets;
    private int _openTickets;
    private bool _isEditing;

    public ObservableCollection<Ticket> Tickets { get; } = new();

    public string Name
    {
        get => _name;
        set
        {
            SetProperty(ref _name, value);
            ValidateForm();
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            SetProperty(ref _description, value);
            ValidateForm();
        }
    }

    public string Priority
    {
        get => _priority;
        set
        {
            SetProperty(ref _priority, value);
            ValidateForm();
        }
    }

    public string SelectedStatus
    {
        get => _selectedStatus;
        set => SetProperty(ref _selectedStatus, value);
    }

    public Ticket? SelectedTicket
    {
        get => _selectedTicket;
        set
        {
            if (SetProperty(ref _selectedTicket, value) && value != null)
                LoadTicket(value);
        }
    }

    public string NameError
    {
        get => _nameError;
        set => SetProperty(ref _nameError, value);
    }

    public string DescriptionError
    {
        get => _descriptionError;
        set => SetProperty(ref _descriptionError, value);
    }

    public string PriorityError
    {
        get => _priorityError;
        set => SetProperty(ref _priorityError, value);
    }

    public int TotalTickets
    {
        get => _totalTickets;
        set => SetProperty(ref _totalTickets, value);
    }

    public int OpenTickets
    {
        get => _openTickets;
        set => SetProperty(ref _openTickets, value);
    }

    public bool IsEditing
    {
        get => _isEditing;
        set => SetProperty(ref _isEditing, value);
    }

    public ICommand SaveCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand ChangeStatusCommand { get; }

    /*
    funkcja: MainViewModel

    opis:
    Inicjalizuje repozytorium, walidator, CommandBus,
    handlery i komendy interfejsu.

    parametry:
    repository, ITicketRepository, repozytorium zgłoszeń
    validator, TicketValidator, walidator zgłoszeń

    zwraca:
    void, nic nie zwraca
    */
    public MainViewModel(
        ITicketRepository repository,
        TicketValidator validator)
    {
        _validator = validator;

        _bus = new CommandBus();

        var handlers = new TicketHandlers(repository, validator);

        _bus.Register<AddTicketCommand>(handlers.Add);
        _bus.Register<DeleteTicketCommand>(handlers.Delete);
        _bus.Register<UpdateTicketCommand>(handlers.Update);
        _bus.Register<ChangeStatusCommand>(handlers.ChangeStatus);

        _bus.RegisterQuery<GetTicketsQuery, IEnumerable<Ticket>>(
            handlers.GetTickets);

        SaveCommand = new Command(async () => await SaveTicket());
        DeleteCommand = new Command(async () => await DeleteTicket());
        ClearCommand = new Command(ClearForm);
        ChangeStatusCommand = new Command(async () => await ChangeStatus());

        foreach (var ticket in _bus.Ask<GetTicketsQuery, IEnumerable<Ticket>>(
                     new GetTicketsQuery()))
        {
            Tickets.Add(ticket);
            ticket.PropertyChanged += Ticket_PropertyChanged;
        }

        Tickets.CollectionChanged += (_, _) => UpdateCounters();

        UpdateCounters();
    }

    /*
    funkcja: ValidateForm

    opis:
    Sprawdza poprawność danych formularza i aktualizuje komunikaty błędów.

    parametry:
    brak

    zwraca:
    bool, informację czy formularz jest poprawny
    */
    public bool ValidateForm()
    {
        var errors = _validator.Validate(Name, Description, Priority);

        NameError = errors.GetValueOrDefault("Name", "");
        DescriptionError = errors.GetValueOrDefault("Description", "");
        PriorityError = errors.GetValueOrDefault("Priority", "");

        return errors.Count == 0;
    }

    /*
    funkcja: SaveTicket

    opis:
    Dodaje nowe zgłoszenie lub zapisuje zmiany istniejącego zgłoszenia.

    parametry:
    brak

    zwraca:
    Task, zakończenie operacji zapisu
    */
    public async Task SaveTicket()
    {
        if (!ValidateForm())
            return;

        try
        {
            if (IsEditing && SelectedTicket != null)
            {
                var editedTicket = new Ticket
                {
                    Id = SelectedTicket.Id,
                    Name = Name.Trim(),
                    Description = Description.Trim(),
                    Priority = Priority,
                    Status = SelectedTicket.Status
                };

                await _bus.Send(new UpdateTicketCommand(editedTicket));
            }
            else
            {
                var ticket = new Ticket
                {
                    Name = Name.Trim(),
                    Description = Description.Trim(),
                    Priority = Priority,
                    Status = "Nowe"
                };

                await _bus.Send(new AddTicketCommand(ticket));

                Tickets.Add(ticket);
                ticket.PropertyChanged += Ticket_PropertyChanged;
            }

            ClearForm();
            UpdateCounters();
        }
        catch (Exception ex)
        {
            await Application.Current!.Windows[0].Page!
                .DisplayAlert("Błąd", ex.Message, "OK");
        }
    }

    /*
    funkcja: DeleteTicket

    opis:
    Usuwa wybrane zgłoszenie.

    parametry:
    brak

    zwraca:
    Task, zakończenie operacji usuwania
    */
    public async Task DeleteTicket()
    {
        if (SelectedTicket == null)
            return;

        var id = SelectedTicket.Id;

        await _bus.Send(new DeleteTicketCommand(id));

        var ticket = Tickets.FirstOrDefault(t => t.Id == id);

        if (ticket != null)
        {
            ticket.PropertyChanged -= Ticket_PropertyChanged;
            Tickets.Remove(ticket);
        }

        ClearForm();
        UpdateCounters();
    }

    /*
    funkcja: ChangeStatus

    opis:
    Zmienia status wybranego zgłoszenia.

    parametry:
    brak

    zwraca:
    Task, zakończenie zmiany statusu
    */
    public async Task ChangeStatus()
    {
        if (SelectedTicket == null)
            return;

        await _bus.Send(new ChangeStatusCommand(
            SelectedTicket.Id,
            SelectedStatus));

        SelectedTicket.Status = SelectedStatus;
        UpdateCounters();
    }

    /*
    funkcja: LoadTicket

    opis:
    Wczytuje dane wybranego zgłoszenia do formularza edycji.

    parametry:
    ticket, Ticket, wybrane zgłoszenie

    zwraca:
    void, nic nie zwraca
    */
    public void LoadTicket(Ticket ticket)
    {
        IsEditing = true;
        Name = ticket.Name;
        Description = ticket.Description;
        Priority = ticket.Priority;
        SelectedStatus = ticket.Status;
    }

    /*
    funkcja: ClearForm

    opis:
    Czyści formularz i wyłącza tryb edycji.

    parametry:
    brak

    zwraca:
    void, nic nie zwraca
    */
    public void ClearForm()
    {
        Name = "";
        Description = "";
        Priority = "";
        SelectedStatus = "Nowe";
        SelectedTicket = null;
        IsEditing = false;

        NameError = "";
        DescriptionError = "";
        PriorityError = "";
    }

    /*
    funkcja: UpdateCounters

    opis:
    Aktualizuje liczbę wszystkich i niezakończonych zgłoszeń.

    parametry:
    brak

    zwraca:
    void, nic nie zwraca
    */
    private void UpdateCounters()
    {
        TotalTickets = Tickets.Count;
        OpenTickets = Tickets.Count(t => t.Status != "Zamknięte");
    }

    private void Ticket_PropertyChanged(
        object? sender,
        PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Ticket.Status))
            UpdateCounters();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetProperty<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));

        return true;
    }
}
