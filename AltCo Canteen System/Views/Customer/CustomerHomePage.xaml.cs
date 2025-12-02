using AltCo_Canteen_System.Services;
using AltCo_Canteen_System.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace AltCo_Canteen_System.Views.Customer
{
    public partial class CustomerHomePage : ContentPage
    {
        private DatabaseService _database;
        public ObservableCollection<ConcessionaireModel> Concessionaires { get; set; }
        public ObservableCollection<ConcessionaireModel> FilteredConcessionaires { get; set; }
        private bool _isSidebarOpen = false;
        private int _cartItemCount = 0;
        private int _notificationCount = 0;

        // For Food items sample
        public ObservableCollection<MenuItemModel> FoodItems { get; set; }
        public ObservableCollection<MenuItemModel> Favorites { get; set; }

        public CustomerHomePage()
        {
            InitializeComponent();
            _database = new DatabaseService();
            Concessionaires = new ObservableCollection<ConcessionaireModel>();
            FilteredConcessionaires = new ObservableCollection<ConcessionaireModel>();

            FoodItems = new ObservableCollection<MenuItemModel>();
            Favorites = new ObservableCollection<MenuItemModel>();

            SetupSidebar();
            LoadConcessionaires();
            LoadSampleFoodItems();
            UpdateGreeting();
            UpdateCartBadge();
            CheckNotifications();

            FoodCollectionView.ItemsSource = FoodItems;
            FavoritesCollectionView.ItemsSource = Favorites;
        }

        private void LoadSampleFoodItems()
        {
            // Sample items - replace with database later
            FoodItems.Add(new MenuItemModel { Id = 1, Name = "Strawberry Shake", Price = 50.00m, ImagePath = "strawberry_shake.png" });
            FoodItems.Add(new MenuItemModel { Id = 2, Name = "Broccoli Lasagna", Price = 80.00m, ImagePath = "broccoli_lasagna.png" });
            FoodItems.Add(new MenuItemModel { Id = 3, Name = "Sushi Wave", Price = 70.00m, ImagePath = "sushi_wave.png" });
        }

        private void SetupSidebar()
        {
            // Setup sidebar event handlers
            if (SidebarContent != null)
            {
                SidebarContent.MyOrdersClicked += async (s, e) =>
                {
                    await CloseSidebar();
                    await Navigation.PushAsync(new MyOrdersPage());
                };

                SidebarContent.LogoutClicked += async (s, e) =>
                {
                    await CloseSidebar();
                    bool confirm = await DisplayAlert("Logout", "Are you sure you want to logout?", "Yes", "No");
                    if (confirm)
                    {
                        Preferences.Clear();
                        await Navigation.PopToRootAsync();
                    }
                };
            }
        }

        private void UpdateGreeting()
        {
            var currentHour = DateTime.Now.Hour;
            string greeting = "Good Day";
            string subGreeting = "Welcome to AltCo Canteen!";

            if (currentHour < 12)
            {
                greeting = "Good Morning!";
                subGreeting = "Rise and Shine! It's Breakfast Time";
            }
            else if (currentHour < 17)
            {
                greeting = "Good Afternoon!";
                subGreeting = "Time for a delicious lunch!";
            }
            else
            {
                greeting = "Good Evening!";
                subGreeting = "Enjoy your dinner!";
            }

            GreetingLabel.Text = greeting;
            SubGreetingLabel.Text = subGreeting;
        }

        private async void LoadConcessionaires()
        {
            try
            {
                var concessionaires = await _database.GetAllConcessionairesAsync();

                Concessionaires.Clear();
                FilteredConcessionaires.Clear();

                foreach (var c in concessionaires.Where(x => x.IsActive))
                {
                    // Set default image if none exists
                    if (string.IsNullOrEmpty(c.StoreImagePath) || !File.Exists(c.StoreImagePath))
                    {
                        c.StoreImagePath = "store_placeholder.png";
                    }

                    // Set default categories if none exists
                    if (string.IsNullOrEmpty(c.Categories))
                    {
                        c.Categories = "Rice Meals, Snacks, Beverages";
                    }

                    Concessionaires.Add(c);
                    FilteredConcessionaires.Add(c);
                }

                StoresCollectionView.ItemsSource = FilteredConcessionaires;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load stores: {ex.Message}", "OK");
            }
        }

        private void UpdateCartBadge()
        {
            // Get cart count from preferences or database
            _cartItemCount = Preferences.Get("CartItemCount", 0);

            if (_cartItemCount > 0)
            {
                CartBadge.IsVisible = true;
                CartBadgeLabel.Text = _cartItemCount > 9 ? "9+" : _cartItemCount.ToString();
            }
            else
            {
                CartBadge.IsVisible = false;
            }
        }

        private async void CheckNotifications()
        {
            try
            {
                // Check for active orders that are ready
                var userId = Preferences.Get("UserId", 0);
                var orders = await _database.GetOrdersByCustomerAsync(userId);

                _notificationCount = orders.Count(o => o.Status == OrderStatus.Serving);

                if (_notificationCount > 0)
                {
                    NotificationBadge.IsVisible = true;
                    NotificationBadgeLabel.Text = _notificationCount > 9 ? "9+" : _notificationCount.ToString();
                }
                else
                {
                    NotificationBadge.IsVisible = false;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error checking notifications: {ex.Message}");
            }
        }

        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = e.NewTextValue?.ToLower() ?? "";

            if (string.IsNullOrWhiteSpace(searchText))
            {
                FilteredConcessionaires.Clear();
                foreach (var c in Concessionaires)
                {
                    FilteredConcessionaires.Add(c);
                }
            }
            else
            {
                FilteredConcessionaires.Clear();
                var filtered = Concessionaires.Where(c =>
                    c.StoreName.ToLower().Contains(searchText) ||
                    c.Categories?.ToLower().Contains(searchText) == true);

                foreach (var c in filtered)
                {
                    FilteredConcessionaires.Add(c);
                }
            }
        }

        private async void OnCartClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CartPage());
        }

        private async void OnNotificationClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Notifications",
                _notificationCount > 0 ?
                $"You have {_notificationCount} order(s) ready for pickup!" :
                "No new notifications",
                "OK");
        }

        private async void OnProfileClicked(object sender, EventArgs e)
        {
            await OpenSidebar();
        }

        private async Task OpenSidebar()
        {
            _isSidebarOpen = true;
            SidebarOverlay.IsVisible = true;
            await ProfileSidebar.TranslateTo(0, 0, 250, Easing.CubicOut);
        }

        private async Task CloseSidebar()
        {
            _isSidebarOpen = false;
            await ProfileSidebar.TranslateTo(-280, 0, 250, Easing.CubicIn);
            SidebarOverlay.IsVisible = false;
        }

        private async void OnOverlayTapped(object sender, EventArgs e)
        {
            if (_isSidebarOpen)
            {
                await CloseSidebar();
            }
        }

        private async void OnRiceMealsClicked(object sender, EventArgs e)
        {
            FilteredConcessionaires.Clear();
            var filtered = Concessionaires.Where(c =>
                c.Categories?.ToLower().Contains("rice") == true);

            foreach (var c in filtered)
            {
                FilteredConcessionaires.Add(c);
            }

            if (!FilteredConcessionaires.Any())
            {
                await DisplayAlert("Info", "No stores with rice meals available", "OK");
            }
        }

        private async void OnSnacksClicked(object sender, EventArgs e)
        {
            FilteredConcessionaires.Clear();
            var filtered = Concessionaires.Where(c =>
                c.Categories?.ToLower().Contains("snack") == true);

            foreach (var c in filtered)
            {
                FilteredConcessionaires.Add(c);
            }

            if (!FilteredConcessionaires.Any())
            {
                await DisplayAlert("Info", "No stores with snacks available", "OK");
            }
        }

        private async void OnBeveragesClicked(object sender, EventArgs e)
        {
            FilteredConcessionaires.Clear();
            var filtered = Concessionaires.Where(c =>
                c.Categories?.ToLower().Contains("beverage") == true);

            foreach (var c in filtered)
            {
                FilteredConcessionaires.Add(c);
            }

            if (!FilteredConcessionaires.Any())
            {
                await DisplayAlert("Info", "No stores with beverages available", "OK");
            }
        }

        private async void OnOrderNowClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button != null && button.CommandParameter is int concessionaireId)
            {
                var concessionaire = Concessionaires.FirstOrDefault(c => c.Id == concessionaireId);
                if (concessionaire != null)
                {
                    await Navigation.PushAsync(new StoreMenuPage(concessionaireId, concessionaire.StoreName));
                }
            }
        }

        private async void OnMyOrdersClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MyOrdersPage());
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            UpdateCartBadge();
            CheckNotifications();
            UpdateGreeting();
        }

        protected override bool OnBackButtonPressed()
        {
            if (_isSidebarOpen)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await CloseSidebar();
                });
                return true;
            }
            return base.OnBackButtonPressed();
        }

        // Bottom tab handlers
        private void ResetTabStyles()
        {
            TabHomeLabel.TextColor = Colors.White;
            TabHomeIcon.Source = "home_icon_white.png";

            TabFoodLabel.TextColor = Color.FromArgb("#90EE90");
            TabFoodIcon.Source = "food_icon_white.png";

            TabFavoritesLabel.TextColor = Color.FromArgb("#90EE90");
            TabFavoritesIcon.Source = "favorite_icon_white.png";

            TabOrdersLabel.TextColor = Color.FromArgb("#90EE90");
            TabOrdersIcon.Source = "receipt_icon_white.png";
        }

        private void ShowHome()
        {
            HomeContent.IsVisible = true;
            FoodContent.IsVisible = false;
            FavoritesContent.IsVisible = false;
        }

        private void ShowFood()
        {
            HomeContent.IsVisible = false;
            FoodContent.IsVisible = true;
            FavoritesContent.IsVisible = false;
        }

        private void ShowFavorites()
        {
            HomeContent.IsVisible = false;
            FoodContent.IsVisible = false;
            FavoritesContent.IsVisible = true;

            FavoritesEmpty.IsVisible = !Favorites.Any();
            FavoritesCollectionView.IsVisible = Favorites.Any();
        }

        private void ShowOrders()
        {
            // navigate to MyOrders
            Device.BeginInvokeOnMainThread(async () => await Navigation.PushAsync(new MyOrdersPage()));
        }

        private void OnTabHomeClicked(object sender, EventArgs e)
        {
            ResetTabStyles();
            TabHomeLabel.TextColor = Colors.White;
            TabHomeIcon.Source = "home_icon_white.png";
            ShowHome();
        }

        private void OnTabFoodClicked(object sender, EventArgs e)
        {
            ResetTabStyles();
            TabFoodLabel.TextColor = Colors.White;
            TabFoodIcon.Source = "food_icon_white.png";
            ShowFood();
        }

        private void OnTabFavoritesClicked(object sender, EventArgs e)
        {
            ResetTabStyles();
            TabFavoritesLabel.TextColor = Colors.White;
            TabFavoritesIcon.Source = "favorite_icon_white.png";
            ShowFavorites();
        }

        private void OnTabOrdersClicked(object sender, EventArgs e)
        {
            ResetTabStyles();
            TabOrdersLabel.TextColor = Colors.White;
            TabOrdersIcon.Source = "receipt_icon_white.png";
            ShowOrders();
        }

        // Food item actions
        private async void OnCheckoutSingleClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var item = button?.CommandParameter as MenuItemModel;
            if (item != null)
            {
                var cartItem = new CartItem
                {
                    MenuItemId = item.Id,
                    Name = item.Name,
                    Price = item.Price,
                    Quantity = 1,
                    ImagePath = item.ImagePath,
                    ConcessionaireId = 0,
                    IsSelected = true
                };

                // Save to cart (for now update preference count)
                var count = Preferences.Get("CartItemCount", 0);
                Preferences.Set("CartItemCount", count + 1);
                UpdateCartBadge();

                await Navigation.PushAsync(new CheckoutSummaryPage(new List<CartItem> { cartItem }));
            }
        }

        // Allow favoriting (simple toggle)
        private void OnFavoriteToggled(MenuItemModel item)
        {
            if (item == null) return;
            if (Favorites.Any(f => f.Id == item.Id))
            {
                var existing = Favorites.First(f => f.Id == item.Id);
                Favorites.Remove(existing);
            }
            else
            {
                Favorites.Add(item);
            }
            ShowFavorites();
        }
    }
}