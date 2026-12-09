using JamonApp.ViewModels;

namespace JamonApp.Views;

public partial class EventosPage : ContentPage
{
    readonly EventosViewModel _vm;

    public EventosPage(EventosViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.CargarCommand.Execute(null);
    }
}
