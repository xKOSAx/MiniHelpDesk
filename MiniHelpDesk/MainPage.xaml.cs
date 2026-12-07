
using MiniHelpDesk.Data;
using MiniHelpDesk.Validation;
using MiniHelpDesk.ViewModels;

namespace MiniHelpDesk;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        BindingContext = new MainViewModel(
            new TicketRepository(),
            new TicketValidator());
    }
}
