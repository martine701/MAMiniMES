using CommunityToolkit.Maui;
using MAMiniMES.Services;
using MAMiniMES.ViewModels;
using MAMiniMES.Views;
using Microcharts.Maui;
using Microsoft.Extensions.Logging;

namespace MAMiniMES
{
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
                })
            .UseMauiCommunityToolkit()
            .UseMicrocharts();

            builder.Services.AddSingleton<MESDataService>();
            // Add these if missing:
            builder.Services.AddTransient<WorkCentersPage>();
            builder.Services.AddTransient<WorkCentersViewModel>();

            return builder.Build();
        }
    }
}
