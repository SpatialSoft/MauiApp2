using MountainMap.Mobile.ViewModels;

namespace MauiApp2;

public partial class AppShell : Shell
{
    private AppShellViewModel _viewModel => (AppShellViewModel)BindingContext;
    
    public AppShell()
    {
        InitializeComponent();

        var viewModel = new AppShellViewModel();

        BindingContext = viewModel;
        //var currentTheme = Application.Current!.RequestedTheme;
        //ThemeSegmentedControl.SelectedIndex = currentTheme == AppTheme.Light ? 0 : 1;

    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        
        try
        {
            _viewModel.BuildNavigation(this);
        }
        catch (Exception ex)
        {
            
        }
    }
}