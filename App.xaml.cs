namespace JamonApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var w = new Window(new AppShell()) { Title = "Jamonero" };
#if WINDOWS
        w.Width = 430;   // tamaño tipo móvil para probar en Windows
        w.Height = 860;
#endif
        return w;
    }
}
