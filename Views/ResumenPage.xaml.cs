using JamonApp.ViewModels;

namespace JamonApp.Views;

public partial class ResumenPage : ContentPage
{
    readonly ResumenViewModel _vm;

    public ResumenPage(ResumenViewModel vm)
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
