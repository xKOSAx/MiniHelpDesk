
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MiniHelpDesk.Models;

/*
klasa: Ticket

opis:
Przechowuje dane pojedynczego zgłoszenia technicznego.
Informuje interfejs o zmianach właściwości.

pola / właściwości:
Id, Guid, unikalny identyfikator zgłoszenia
Name, string, nazwa zgłoszenia
Description, string, opis problemu
Priority, string, priorytet zgłoszenia
Status, string, aktualny status zgłoszenia
*/

public class Ticket : INotifyPropertyChanged
{
    private string _name = "";
    private string _description = "";
    private string _priority = "Niski";
    private string _status = "Nowe";

    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public string Priority
    {
        get => _priority;
        set => SetProperty(ref _priority, value);
    }

    public string Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    /*
    funkcja: SetProperty

    opis:
    Zmienia wartość właściwości i powiadamia interfejs o zmianie.

    parametry:
    field, ref T, pole przechowujące aktualną wartość
    value, T, nowa wartość właściwości
    propertyName, string, nazwa zmienianej właściwości

    zwraca:
    bool, informację czy wartość została zmieniona
    */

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
