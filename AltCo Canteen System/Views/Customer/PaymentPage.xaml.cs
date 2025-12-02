using AltCo_Canteen_System.Models;
using AltCo_Canteen_System.Services;

namespace AltCo_Canteen_System.Views.Customer
{
    public partial class PaymentPage : ContentPage
    {
        private List<CartItem> _orderItems;
        private string _orderNumber;
        private DatabaseService _database;

        public PaymentPage(List<CartItem> orderItems, string orderNumber)
        {
            InitializeComponent();
            _orderItems = orderItems;
            _orderNumber = orderNumber;
            _database = new DatabaseService();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnPaymentMethodSelected(object sender, EventArgs e)
        {
            var button = sender as Button;
            string paymentMethod = button?.CommandParameter?.ToString();

            if (string.IsNullOrEmpty(paymentMethod))
                return;

            bool confirm = await DisplayAlert("Confirm Payment",
                $"Proceed with {paymentMethod} payment?", "Yes", "No");

            if (!confirm)
                return;

            var customerId = Preferences.Get("UserId", 0);
            var concessionaireId = _orderItems.First().ConcessionaireId;

            var order = new Order
            {
                CustomerId = customerId,
                ConcessionaireId = concessionaireId,
                TotalAmount = _orderItems.Sum(item => item.Price * item.Quantity),
                Status = OrderStatus.Active,
                PaymentMethod = paymentMethod switch
                {
                    "Cash" => PaymentMethod.Cash,
                    "GCash" => PaymentMethod.GCash,
                    "Maya" => PaymentMethod.Maya,
                    _ => PaymentMethod.Cash
                },
                OrderDate = DateTime.Now
            };

            await _database.SaveOrderAsync(order);
            await DisplayAlert("Success", "Order placed successfully!", "OK");
            await Navigation.PopToRootAsync();
        }
    }
}