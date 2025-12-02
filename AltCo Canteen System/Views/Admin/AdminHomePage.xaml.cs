namespace AltCo_Canteen_System.Views.Admin
{
    public partial class AdminHomePage : ContentPage
    {
        public AdminHomePage()
        {
            InitializeComponent();
        }

        private async void OnCreateClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddConcessionPage());
        }

        private async void OnUpdateClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new UpdateConcessionPage());
        }
    }
}