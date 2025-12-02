using AltCo_Canteen_System.Services;
using AltCo_Canteen_System.Models;

namespace AltCo_Canteen_System.Views.Concessionaire
{
    public partial class ConcessionaireHomePage : ContentPage
    {
        private DatabaseService _database;
        private int _concessionaireId;
        private List<MenuItemModel> _menuItems;

        public ConcessionaireHomePage()
        {
            InitializeComponent();
            _database = new DatabaseService();
            _concessionaireId = Preferences.Get("ConcessionaireId", 0);
            _menuItems = new List<MenuItemModel>();
            LoadConcessionaireData();
        }

        private async void LoadConcessionaireData()
        {
            try
            {
                _menuItems = await _database.GetMenuItemsByConcessionaireAsync(_concessionaireId);
                var concessionaire = await _database.GetConcessionaireByNameAsync(
                    Preferences.Get("ConcessionaireName", ""));

                if (concessionaire != null)
                {
                    StoreNameLabel.Text = concessionaire.StoreName.ToUpper();
                    StoreTitleLabel.Text = concessionaire.StoreName;

                    // Load store image if exists
                    if (!string.IsNullOrEmpty(concessionaire.StoreImagePath) && File.Exists(concessionaire.StoreImagePath))
                    {
                        StoreLogoImage.Source = ImageSource.FromFile(concessionaire.StoreImagePath);
                    }

                    // Load categories if exists
                    if (!string.IsNullOrEmpty(concessionaire.Categories))
                    {
                        StoreCategoriesLabel.Text = concessionaire.Categories;
                    }
                }

                // Update menu count
                MenuCountLabel.Text = $"({_menuItems.Count} items)";

                // Show/hide empty state
                EmptyStateView.IsVisible = _menuItems.Count == 0;

                // Display menu items
                MenuItemsGrid.Children.Clear();
                int row = 0, col = 0;
                foreach (var item in _menuItems)
                {
                    var frame = CreateMenuItemFrame(item);
                    MenuItemsGrid.Add(frame, col, row);
                    col++;
                    if (col > 1)
                    {
                        col = 0;
                        row++;
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load data: {ex.Message}", "OK");
            }
        }

        private Frame CreateMenuItemFrame(MenuItemModel item)
        {
            var frame = new Frame
            {
                Padding = 0,
                CornerRadius = 15,
                HasShadow = true
            };

            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += (s, e) => OnMenuItemTapped(item);
            frame.GestureRecognizers.Add(tapGesture);

            var grid = new Grid
            {
                RowDefinitions =
                {
                    new RowDefinition { Height = 120 },
                    new RowDefinition { Height = GridLength.Auto },
                    new RowDefinition { Height = GridLength.Auto }
                }
            };

            // Image
            var imagePath = item.ImagePath;
            if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
            {
                imagePath = "placeholder.png";
            }

            var image = new Image
            {
                Source = imagePath,
                Aspect = Aspect.AspectFill
            };
            Grid.SetRow(image, 0);

            // Name
            var nameLabel = new Label
            {
                Text = item.Name,
                FontSize = 14,
                FontAttributes = FontAttributes.Bold,
                HorizontalOptions = LayoutOptions.Center,
                Margin = new Thickness(5, 5, 5, 0)
            };
            Grid.SetRow(nameLabel, 1);

            // Price and Edit button
            var infoGrid = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition { Width = GridLength.Star },
                    new ColumnDefinition { Width = GridLength.Auto }
                },
                Margin = new Thickness(5, 0, 5, 5)
            };

            var priceLabel = new Label
            {
                Text = $"₱{item.Price:F2}",
                FontSize = 12,
                TextColor = Color.FromArgb("#006837"),
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center
            };
            Grid.SetColumn(priceLabel, 0);

            var editButton = new Button
            {
                Text = "✏️",
                FontSize = 16,
                BackgroundColor = Color.FromArgb("#FDB91A"),
                TextColor = Colors.White,
                CornerRadius = 8,
                HeightRequest = 30,
                WidthRequest = 35,
                Padding = 0
            };
            editButton.Clicked += (s, e) => OnEditMenuItemClicked(item);
            Grid.SetColumn(editButton, 1);

            infoGrid.Children.Add(priceLabel);
            infoGrid.Children.Add(editButton);
            Grid.SetRow(infoGrid, 2);

            grid.Children.Add(image);
            grid.Children.Add(nameLabel);
            grid.Children.Add(infoGrid);

            frame.Content = grid;
            return frame;
        }

        private async void OnMenuItemTapped(MenuItemModel item)
        {
            await DisplayAlert(item.Name, $"Price: ₱{item.Price:F2}\nQuantity: {item.QuantityAvailable}\nTap edit button to modify", "OK");
        }

        private async void OnEditMenuItemClicked(MenuItemModel item)
        {
            await Navigation.PushAsync(new AddMenuItemPage(item));
        }

        private async void OnUploadStoreImageClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ConcessionaireProfilePage());
        }

        private async void OnAddMenuItemClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddMenuItemPage());
        }

        private async void OnEditMenuClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new EditMenuPage());
        }

        private async void OnProfileClicked(object sender, EventArgs e)
        {
            string action = await DisplayActionSheet("Menu", "Cancel", null,
                "Store Profile", "Manage Menu", "View Orders", "Log out");

            switch (action)
            {
                case "Store Profile":
                    await Navigation.PushAsync(new ConcessionaireProfilePage());
                    break;
                case "Manage Menu":
                    await Navigation.PushAsync(new EditMenuPage());
                    break;
                case "View Orders":
                    await DisplayAlert("Info", "View orders - to be implemented", "OK");
                    break;
                case "Log out":
                    await LogoutAsync();
                    break;
            }
        }

        // NEW METHOD - MAKE SURE THIS IS HERE
        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Logout", "Are you sure you want to logout?", "Yes", "No");
            if (confirm)
            {
                await LogoutAsync();
            }
        }

        // NEW METHOD - MAKE SURE THIS IS HERE
        private async Task LogoutAsync()
        {
            Preferences.Clear();
            await Navigation.PopToRootAsync();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadConcessionaireData();
        }
    }
}