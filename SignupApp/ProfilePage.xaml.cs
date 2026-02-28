using System.Web;

namespace SignupApp;

[QueryProperty(nameof(Username), "Username")]
[QueryProperty(nameof(Email), "Email")]
public partial class ProfilePage : ContentPage
{
    private string username;
    private string email;

    public string Username
    {
        get => username;
        set
        {
            username = HttpUtility.UrlDecode(value);
            OnPropertyChanged();
        }
    }

    public string Email
    {
        get => email;
        set
        {
            email = HttpUtility.UrlDecode(value);
            OnPropertyChanged();
        }
    }

    public ProfilePage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private async void OnSignOutClicked(object sender, EventArgs e)
    {
        // Reset navigation stack and return to SignupPage
        await Shell.Current.GoToAsync("//SignupPage");
    }
}