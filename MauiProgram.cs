using JamonApp.Services;
using JamonApp.ViewModels;
using JamonApp.Views;
#if ANDROID
using Plugin.LocalNotification;
#endif

namespace JamonApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
#if ANDROID
        builder.UseLocalNotification();
#endif

        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<NotificationService>();
        builder.Services.AddSingleton<AiService>();

        builder.Services.AddTransient<EventosViewModel>();
        builder.Services.AddTransient<EventoEditViewModel>();
        builder.Services.AddTransient<CobrosViewModel>();
        builder.Services.AddTransient<ResumenViewModel>();
        builder.Services.AddTransient<AjustesViewModel>();

        builder.Services.AddTransient<EventosPage>();
        builder.Services.AddTransient<EventoEditPage>();
        builder.Services.AddTransient<CobrosPage>();
        builder.Services.AddTransient<ResumenPage>();
        builder.Services.AddTransient<AjustesPage>();

        return builder.Build();
    }
}
