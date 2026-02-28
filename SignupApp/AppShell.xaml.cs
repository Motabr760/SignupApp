namespace SignupApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register ProfilePage route
        Routing.RegisterRoute("ProfilePage", typeof(ProfilePage));
    }
}