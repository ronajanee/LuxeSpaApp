namespace LuxeSpaApp
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            string username = usernameEntry.Text;
            string password = passwordEntry.Text;

            // Temporary dummy check (replace with database/auth later)
            if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
            {
                try
                {
                    // Use Shell navigation to go to DashboardPage
                    await Shell.Current.GoToAsync($"//{nameof(DashboardPage)}");
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Navigation Error", ex.ToString(), "OK");
                }
            }
            else
            {
                await DisplayAlert("Login Failed", "Please enter username and password.", "OK");
            }
        }
    }
}
