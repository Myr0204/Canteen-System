using AltCo_Canteen_System.Models;
using System.Collections.ObjectModel;

namespace AltCo_Canteen_System.Views.Customer
{
    public partial class CheckoutSummaryPage : ContentPage
    {
        public ObservableCollection<CartItem> OrderItems { get; set; }
        private string _orderNumber;

        public CheckoutSummaryPage(List<CartItem> items)
        {
            InitializeComponent();
            OrderItems = new ObservableCollection<CartItem>(items);
            _orderNumber = GenerateOrderNumber();

            OrderNumberLabel.Text = $"Order No. {_orderNumber}";
            OrderItemsCollectionView.ItemsSource = OrderItems;

            CalculateTotal();
        }

        private string GenerateOrderNumber()
        {
            return DateTime.Now.ToString("yyMMddHHmmss");
        }

        private void CalculateTotal()
        {
            decimal subtotal = OrderItems.Sum(item => item.Price * item.Quantity);
            SubtotalLabel.Text = subtotal.ToString("F2");
            TotalLabel.Text = subtotal.ToString("F2");
        }

        private void OnDecreaseQuantity(object sender, EventArgs e)
        {
            var button = sender as Button;
            var item = button?.CommandParameter as CartItem;

            if (item != null && item.Quantity > 1)
            {
                item.Quantity--;
                RefreshView();
            }
        }

        private void OnIncreaseQuantity(object sender, EventArgs e)
        {
            var button = sender as Button;
            var item = button?.CommandParameter as CartItem;

            if (item != null)
            {
                item.Quantity++;
                RefreshView();
            }
        }

        private void RefreshView()
        {
            OrderItemsCollectionView.ItemsSource = null;
            OrderItemsCollectionView.ItemsSource = OrderItems;
            CalculateTotal();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnOrderNowClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PaymentPage(OrderItems.ToList(), _orderNumber));
        }
    }
}