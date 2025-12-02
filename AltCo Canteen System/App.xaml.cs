using AltCo_Canteen_System.Views;

namespace AltCo_Canteen_System
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Clear preferences to reset any saved login
            Preferences.Clear();

            // Start with RoleSelectionPage
            MainPage = new NavigationPage(new RoleSelectionPage())
            {
                BarBackgroundColor = Color.FromArgb("#006837"),
                BarTextColor = Colors.White
            };
        }
    }
}