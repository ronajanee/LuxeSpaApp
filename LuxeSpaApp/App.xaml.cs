namespace LuxeSpaApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Set MainPage to AppShell for Shell navigation
            MainPage = new AppShell();
            // Ensure LoginPage is the initial route
            Shell.Current.GoToAsync("//LoginPage");
        }
    }
}
