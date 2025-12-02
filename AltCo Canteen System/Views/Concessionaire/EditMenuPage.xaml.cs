using AltCo_Canteen_System.Services;
using AltCo_Canteen_System.Models;
using System.Collections.ObjectModel;

namespace AltCo_Canteen_System.Views.Concessionaire
{
    public partial class EditMenuPage : ContentPage
    {
        private DatabaseService _database;
        private int _concessionaireId;
        public ObservableCollection<MenuItemModel> MenuItems { get; set; }

        public EditMenuPage()
        {
            InitializeComponent();
            _database = new DatabaseService();
            _concessionaireId = Preferences.Get("ConcessionaireId", 0);
            MenuItems = new ObservableCollection<MenuItemModel>();
            LoadMenuItems();
        }

        private async void LoadMenuItems()
        {
            var items = await _database.GetMenuItemsByConcessionaireAsync(_concessionaireId);
            MenuItems.Clear();
            foreach (var item in items)
            {
                MenuItems.Add(item);
            }
            MenuItemsCollectionView.ItemsSource = MenuItems;
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnAddMenuClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddMenuItemPage());
        }

        private async void OnEditItemClicked(object sender, EventArgs e)
        {
            var image = sender as Image;
            var menuItem = image?.BindingContext as MenuItemModel;

            if (menuItem != null)
            {
                await Navigation.PushAsync(new AddMenuItemPage(menuItem));
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadMenuItems();
        }
    }
}