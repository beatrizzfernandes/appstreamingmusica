using Microsoft.Extensions.Logging;
using CreatorPlatform.Maui.Data;

namespace CreatorPlatform.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        Database.EnsureCreated();
        builder.Services.AddSingleton<IPlaylistRepository, PlaylistRepository>();
        return builder.Build();

    }
}
