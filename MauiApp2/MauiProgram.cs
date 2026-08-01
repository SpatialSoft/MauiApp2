using Microsoft.Extensions.Logging;
using Esri.ArcGISRuntime.Toolkit.Maui;
using Esri.ArcGISRuntime.Maui;
using CommunityToolkit.Maui;
using MountainMap.Mobile;

namespace MauiApp2;
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().ConfigureFonts(fonts =>
        {
            fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
        }).UseArcGISToolkit()
            .UseArcGISRuntime()
            .UseMauiCommunityToolkit().ConfigureApp();
        
#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}