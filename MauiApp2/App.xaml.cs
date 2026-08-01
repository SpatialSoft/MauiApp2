using Microsoft.Extensions.DependencyInjection;
using MountainMap.Data.Types;

namespace MauiApp2;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        Klyk.Mobile.App.AppId = 3;
        // MountainMap.Mobile.App.ResortId = 7;
        //     
        // MountainMap.Mobile.App.Activities = new ActivityType[1];
        // MountainMap.Mobile.App.Activities[0] = ActivityType.Ski;
        // MountainMap.Mobile.App.Init();
        
        MountainMap.Mobile.App.ResortId = 7;
            
        MountainMap.Mobile.App.Activities = new ActivityType[1];
        MountainMap.Mobile.App.Activities[0] = ActivityType.Ski;
        MountainMap.Mobile.App.Init();
        
        return new Window(new AppShell());
    }
}