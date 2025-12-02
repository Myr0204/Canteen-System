using AltCo_Canteen_System.Models;
using System.Collections.ObjectModel;
using System;
using System.Linq;
using System.Collections.Generic;

namespace AltCo_Canteen_System.Views.Customer
{
    public partial class CartPage : ContentPage
    {
        public ObservableCollection<CartItem> CartItems { get; set; }

        public CartPage()
        {
            InitializeComponent();
            CartItems = new ObservableCollection<CartItem>();

            // Sample data - replace with actual cart data from database/preferences
            LoadSampleCartData();

            CartItemsCollectionView.ItemsSource = CartItems;
        }

        private void LoadSampleCartData()
        {
            // TODO: Load actual cart data from database or preferences
            CartItems.Add(new CartItem
            {
                MenuItemId = 1,
                Name = "Strawberry Shake",
                Price = 50.00m,
                Quantity = 1,
                ImagePath = "strawberry_shake.png",
                ConcessionaireId = 1,
                IsSelected = false
            });

            CartItems.Add(new CartItem
            {
                MenuItemId = 2,
                Name = "Broccoli Lasagna",
                Price = 80.00m,
                Quantity = 1,
                ImagePath = "broccoli_lasagna.png",
                ConcessionaireId = 1,
                IsSelected = false
            });
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private void OnSelectAllChanged(object sender, CheckedChangedEventArgs e)
        {
            foreach (var item in CartItems)
            {
                item.IsSelected = e.Value;
            }
            // No need to reset the ItemsSource; property change notifications will update the UI
        }

        private void OnItemCheckChanged(object sender, CheckedChangedEventArgs e)
        {
            // Update SelectAll checkbox if all items are selected
            bool allSelected = CartItems.Any() && CartItems.All(item => item.IsSelected);
            SelectAllCheckBox.IsChecked = allSelected;
        }

        private async void OnCheckoutSingleClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var item = button?.CommandParameter as CartItem;

            if (item != null)
            {
                var itemsToCheckout = new List<CartItem> { item };
                await Navigation.PushAsync(new CheckoutSummaryPage(itemsToCheckout));
            }
        }

        private async void OnRemoveSingleClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var item = button?.CommandParameter as CartItem;

            if (item != null)
            {
                bool answer = await DisplayAlert("Remove Item",
                    $"Remove {item.Name} from cart?", "Yes", "No");

                if (answer)
                {
                    CartItems.Remove(item);
                    await Navigation.PushAsync(new ItemRemovedPage());
                }
            }
        }

        private async void OnHomeClicked(object sender, EventArgs e)
        {
            await Navigation.PopToRootAsync();
        }
    }
}