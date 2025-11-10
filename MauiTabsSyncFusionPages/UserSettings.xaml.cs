namespace MauiTabsSyncFusionPages;

public partial class UserSettings : ContentPage
{
	public UserSettings()
	{
		InitializeComponent();

        DarkModeSwitch.IsToggled = Application.Current!.RequestedTheme == AppTheme.Dark;
    }

    private void DarkModeSwitch_Toggled(object sender, ToggledEventArgs e)
    {
        Application.Current!.UserAppTheme = e.Value ? AppTheme.Dark : AppTheme.Light;
    }
}