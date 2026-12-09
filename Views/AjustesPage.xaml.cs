using JamonApp.ViewModels;

namespace JamonApp.Views;

public partial class AjustesPage : ContentPage
{
    readonly AjustesViewModel _vm;

    public AjustesPage(AjustesViewModel vm)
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
