using JamonApp.ViewModels;

namespace JamonApp.Views;

public partial class EventoEditPage : ContentPage
{
    public EventoEditPage(EventoEditViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
