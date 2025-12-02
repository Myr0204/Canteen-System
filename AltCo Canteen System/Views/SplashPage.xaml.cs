using AltCo_Canteen_System.Views.Admin;
using AltCo_Canteen_System.Views.Customer;
using AltCo_Canteen_System.Views.Concessionaire;

namespace AltCo_Canteen_System.Views
{
    public partial class SplashPage : ContentPage
    {
        public SplashPage()
        {
            InitializeComponent();
            NavigateToMainPage();
        }

        private async void NavigateToMainPage()
        {
            // Show splash for 3 seconds
            await Task.Delay(3000);

            // Check if user is already logged in
            var userId = Preferences.Get("UserId", 0);
            var concessionaireId = Preferences.Get("ConcessionaireId", 0);
            var userRole = Preferences.Get("UserRole", string.Empty);

            ContentPage targetPage;

            // Navigate based on stored credentials
            if (!string.IsNullOrEmpty(userRole))
            {
                switch (userRole)
                {
                    case "Admin":
                        targetPage = new AdminHomePage();
                        break;
                    case "Concessionaire":
                        if (concessionaireId != 0)
                        {
                            targetPage = new ConcessionaireHomePage();
                        }
                        else
                        {
                            targetPage = new RoleSelectionPage();
                        }
                        break;
                    case "Customer":
                        if (userId != 0)
                        {
                            targetPage = new CustomerHomePage();
                        }
                        else
                        {
                            targetPage = new RoleSelectionPage();
                        }
                        break;
                    default:
                        targetPage = new RoleSelectionPage();
                        break;
                }
            }
            else
            {
                // No user logged in, go to RoleSelectionPage
                targetPage = new RoleSelectionPage();
            }

            await Navigation.PushAsync(targetPage);

            // Remove splash page from navigation stack
            Navigation.RemovePage(this);
        }
    }
}
