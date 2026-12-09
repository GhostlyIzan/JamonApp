using JamonApp.Views;

namespace JamonApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(EventoEditPage), typeof(EventoEditPage));
    }
}
