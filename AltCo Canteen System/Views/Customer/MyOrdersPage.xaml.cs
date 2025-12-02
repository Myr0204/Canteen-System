using AltCo_Canteen_System.Services;
using AltCo_Canteen_System.Models;
using System.Collections.ObjectModel;

namespace AltCo_Canteen_System.Views.Customer
{
    public class OrderViewModel
    {
        public int OrderId { get; set; }
        public string MenuItemName { get; set; }
        public string ImagePath { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int Quantity { get; set; }
        public OrderStatus Status { get; set; }

        // Status Properties
        public bool IsActive => Status == OrderStatus.Active || Status == OrderStatus.Prepping || Status == OrderStatus.Serving;
        public bool IsCompleted => Status == OrderStatus.Completed;
        public bool IsCancelled => Status == OrderStatus.Cancelled;

        public string StatusText
        {
            get
            {
                return Status switch
                {
                    OrderStatus.Active => "Order Placed",
                    OrderStatus.Prepping => "Preparing",
                    OrderStatus.Serving => "Ready for Pickup",
                    OrderStatus.Completed => "Completed",
                    OrderStatus.Cancelled => "Cancelled",
                    _ => "Unknown"
                };
            }
        }

        public Color StatusColor
        {
            get
            {
                return Status switch
                {
                    OrderStatus.Active => Color.FromArgb("#FDB91A"),
                    OrderStatus.Prepping => Color.FromArgb("#FF8C00"),
                    OrderStatus.Serving => Color.FromArgb("#006837"),
                    OrderStatus.Completed => Color.FromArgb("#006837"),
                    OrderStatus.Cancelled => Color.FromArgb("#DC3545"),
                    _ => Colors.Gray
                };
            }
        }

        // Original order data for reordering
        public int MenuItemId { get; set; }
        public int ConcessionaireId { get; set; }
        public decimal Price { get; set; }
    }

    public partial class MyOrdersPage : ContentPage
    {
        private DatabaseService _database;
        private ObservableCollection<OrderViewModel> AllOrders { get; set; }
        private ObservableCollection<OrderViewModel> DisplayedOrders { get; set; }
        private string _currentTab = "Active";

        public MyOrdersPage()
        {
            InitializeComponent();
            _database = new DatabaseService();
            AllOrders = new ObservableCollection<OrderViewModel>();
            DisplayedOrders = new ObservableCollection<OrderViewModel>();
            OrdersCollectionView.ItemsSource = DisplayedOrders;

            LoadOrders();
        }

        private async void LoadOrders()
        {
            try
            {
                var userId = Preferences.Get("UserId", 0);
                var orders = await _database.GetOrdersByCustomerAsync(userId);

                AllOrders.Clear();

                // Convert orders to ViewModels
                foreach (var order in orders.OrderByDescending(o => o.OrderDate))
                {
                    AllOrders.Add(new OrderViewModel
                    {
                        OrderId = order.Id,
                        MenuItemName = "Order #" + order.Id,
                        ImagePath = "food_placeholder.png",
                        OrderDate = order.OrderDate,
                        TotalAmount = order.TotalAmount,
                        Quantity = 1,
                        Status = order.Status,
                        ConcessionaireId = order.ConcessionaireId
                    });
                }

                FilterOrders();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load orders: {ex.Message}", "OK");
            }
        }

        private void FilterOrders()
        {
            DisplayedOrders.Clear();

            IEnumerable<OrderViewModel> filteredOrders = _currentTab switch
            {
                "Active" => AllOrders.Where(o => o.IsActive),
                "Completed" => AllOrders.Where(o => o.IsCompleted),
                "Cancelled" => AllOrders.Where(o => o.IsCancelled),
                _ => AllOrders
            };

            foreach (var order in filteredOrders)
            {
                DisplayedOrders.Add(order);
            }

            EmptyStateView.IsVisible = !DisplayedOrders.Any();

            EmptyStateMessage.Text = _currentTab switch
            {
                "Active" => "No active orders",
                "Completed" => "No completed orders yet",
                "Cancelled" => "No cancelled orders",
                _ => "Start ordering to see your orders here"
            };
        }

        private void OnActiveTabClicked(object sender, EventArgs e)
        {
            _currentTab = "Active";
            UpdateTabButtons();
            FilterOrders();
        }

        private void OnCompletedTabClicked(object sender, EventArgs e)
        {
            _currentTab = "Completed";
            UpdateTabButtons();
            FilterOrders();
        }

        private void OnCancelledTabClicked(object sender, EventArgs e)
        {
            _currentTab = "Cancelled";
            UpdateTabButtons();
            FilterOrders();
        }

        private void UpdateTabButtons()
        {
            ActiveTabButton.BackgroundColor = Colors.White;
            ActiveTabButton.TextColor = Color.FromArgb("#006837");
            CompletedTabButton.BackgroundColor = Colors.White;
            CompletedTabButton.TextColor = Color.FromArgb("#006837");
            CancelledTabButton.BackgroundColor = Colors.White;
            CancelledTabButton.TextColor = Color.FromArgb("#006837");

            switch (_currentTab)
            {
                case "Active":
                    ActiveTabButton.BackgroundColor = Color.FromArgb("#006837");
                    ActiveTabButton.TextColor = Colors.White;
                    break;
                case "Completed":
                    CompletedTabButton.BackgroundColor = Color.FromArgb("#006837");
                    CompletedTabButton.TextColor = Colors.White;
                    break;
                case "Cancelled":
                    CancelledTabButton.BackgroundColor = Color.FromArgb("#006837");
                    CancelledTabButton.TextColor = Colors.White;
                    break;
            }
        }

        private async void OnOrderAgainClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var order = button?.CommandParameter as OrderViewModel;

            if (order != null)
            {
                await DisplayAlert("Success", "Items added to cart!", "OK");

                var currentCount = Preferences.Get("CartItemCount", 0);
                Preferences.Set("CartItemCount", currentCount + order.Quantity);

                await Navigation.PopAsync();
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PopToRootAsync();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadOrders();
        }
    }
}