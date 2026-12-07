
namespace MiniHelpDesk.Validation;

/*
klasa: TicketValidator

opis:
Sprawdza poprawność danych zgłoszenia przed zapisaniem.

pola / właściwości:
brak
*/

public class TicketValidator
{
    /*
    funkcja: Validate

    opis:
    Sprawdza nazwę, opis i priorytet zgłoszenia.

    parametry:
    name, string, nazwa zgłoszenia
    description, string, opis zgłoszenia
    priority, string, wybrany priorytet

    zwraca:
    Dictionary<string, string>, lista błędów walidacji
    */

    public Dictionary<string, string> Validate(
        string name,
        string description,
        string priority)
    {
        var errors = new Dictionary<string, string>();

        if (string.IsNullOrWhiteSpace(name) ||
            name.Trim().Length < 3)
        {
            errors["Name"] =
                "Nazwa musi mieć minimum 3 znaki.";
        }

        if (string.IsNullOrWhiteSpace(description) ||
            description.Trim().Length < 10)
        {
            errors["Description"] =
                "Opis musi mieć minimum 10 znaków.";
        }

        if (string.IsNullOrWhiteSpace(priority) ||
            !new[] { "Niski", "Średni", "Wysoki" }
                .Contains(priority))
        {
            errors["Priority"] =
                "Wybierz prawidłowy priorytet.";
        }

        return errors;
    }
}
