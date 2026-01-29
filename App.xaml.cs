namespace journal;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
		// Require login on every app start
		Microsoft.Maui.Storage.Preferences.Set("user.logged", false);
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new MainPage()) { Title = "journal" };
	}
}
