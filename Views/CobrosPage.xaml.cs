using JamonApp.ViewModels;

namespace JamonApp.Views;

public partial class CobrosPage : ContentPage
{
    readonly CobrosViewModel _vm;

    public CobrosPage(CobrosViewModel vm)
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
