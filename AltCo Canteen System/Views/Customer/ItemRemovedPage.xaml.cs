namespace AltCo_Canteen_System.Views.Customer
{
    public partial class ItemRemovedPage : ContentPage
    {
        public ItemRemovedPage()
        {
            InitializeComponent();

            // Auto-navigate back to cart after 2 seconds
            StartAutoReturn();
        }

        private async void StartAutoReturn()
        {
            await Task.Delay(2000); // Wait 2 seconds
            await Navigation.PopAsync(); // Go back to cart
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnBackToCartClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}