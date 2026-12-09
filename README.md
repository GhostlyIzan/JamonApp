# Jamonero – event planner for a professional ham carver

A **.NET MAUI** (Android) app with local **SQLite** storage, reminders and an optional **AI assistant**, built to manage the bookings of a professional ham carver (weddings, communions, company events…).

## Screenshots

<!-- Add your screenshots to a "screenshots" folder and uncomment these lines:
![Events](screenshots/events.png)
![Payments](screenshots/payments.png)
![Summary](screenshots/summary.png)
-->

## Features

- **Events**: date, event time, arrival time, place, number of hams, phone, price, deposit, notes and when the client booked.
- **Reminders**: the evening before (20:00), 2 hours before arrival time, and on the expected payment day.
- **Overlap detection**: warns when an event clashes with another one on the same day (about 3 hours per event is assumed).
- **Payments**: list of pending payments, total owed, days overdue and a "paid" button.
- **Summary**: events, hams and income per year and per month.
- **AI assistant (optional)**: paste the client's WhatsApp message and the form is filled in automatically.
- **Extras**: call the client, open the place in Google Maps, share the event on WhatsApp and JSON backup.

## Tech stack

- C# / .NET 9 / .NET MAUI
- MVVM with [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet)
- SQLite ([sqlite-net-pcl](https://github.com/praeclarum/sqlite-net))
- [Plugin.LocalNotification](https://github.com/thudugala/Plugin.LocalNotification)
- Anthropic API (Claude) for message parsing

## Getting started

Requirements: Visual Studio 2022 with the **.NET Multi-platform App UI** workload and the .NET 9 SDK.

```bash
git clone https://github.com/YOUR_USERNAME/YOUR_REPOSITORY.git
dotnet workload install maui-android
```

1. Open `JamonApp.sln` in Visual Studio.
2. Connect your phone with USB debugging enabled (or start an emulator).
3. Press **F5**, or from the terminal:
   ```bash
   dotnet build -t:Run -f net9.0-android
   ```

To generate an APK you can install on a phone:

```bash
dotnet publish -f net9.0-android -c Release -p:AndroidPackageFormat=apk
```

The APK is created in `bin/Release/net9.0-android/publish/`. Publishing on the Play Store would require signing it.

### Try it on Windows (no phone needed)

In Visual Studio pick **Windows Machine** as the device and press ▶. On Windows, reminders are not scheduled and phone calls are not available; everything else works the same. It requires the MAUI workload and the Windows 10 SDK (19041).

## AI assistant

Open the **Settings** tab and paste an Anthropic API key (from [console.anthropic.com](https://console.anthropic.com)). The key is stored encrypted on the device (`SecureStorage`) and is never part of the source code. Each message analysed costs a fraction of a cent.

> Note: keeping the key inside the app is fine for personal or family use. If the app is ever published, move the API call to a small backend of your own so the key is not exposed.

## Project structure

| Folder | Description |
|---|---|
| `Models/` | Data model and display texts (`Evento.cs`) |
| `Services/` | SQLite database, notifications and AI service |
| `ViewModels/` | Screen logic (MVVM) |
| `Views/` | XAML pages |
| `Platforms/` | Android and Windows specific files |

## Author

GhostlyIzan
