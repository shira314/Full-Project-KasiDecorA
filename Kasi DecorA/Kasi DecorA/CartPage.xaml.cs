using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Kasi_DecorA
{
    public partial class CartPage : Page
    {
        private string baseUrl = "http://localhost:5075/api/Controllers/";
        private List<ItemCart> myCart = new List<ItemCart>();

        public CartPage()
        {
            InitializeComponent();
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                
                if (GlobalData.ConnectedCustomer == null)
                {
                    MessageBox.Show("Error: No customer connected. Please log in again. 🐾");
                    return;
                }

                int currentId = GlobalData.ConnectedCustomer.Id;

                using (var client = new HttpClient())
                {
                    var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                    
                    var cartResponse = await client.GetAsync($"{baseUrl}ItemCartByCustomer/{currentId}");


                    if (cartResponse.IsSuccessStatusCode)
                    {
                        myCart = await cartResponse.Content.ReadFromJsonAsync<List<ItemCart>>(options);

                        lstCartItems.ItemsSource = myCart;
                        UpdateSummary();
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Error: " + ex.Message);
            }
        }
        private void UpdateSummary()
        {
            double totalPrice = 0;
            int totalItems = 0;

            foreach (var cartItem in myCart)
            {
                
                if (cartItem.Item != null &&
                    double.TryParse(cartItem.Item.Price.ToString(), out double price) &&
                    int.TryParse(cartItem.Amount.ToString(), out int qty))
                {
                    totalPrice += (price * qty);
                    totalItems += qty;
                }
            }

            lblItemCount.Text = $"Items: {totalItems}";
            lblTotalPrice.Text = $"Total: {totalPrice:N2} ₪";
        }

        private void PlaceOrder_Click(object sender, RoutedEventArgs e)
        {
            if (myCart.Count == 0)
            {
                MessageBox.Show("Your cart is empty! 🐾");
                return;
            }

            NavigationService.Navigate(new CheckoutPage(myCart));
        }
        private async void RemoveItem_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var itemToDelete = button?.Tag as ItemCart;

            if (itemToDelete != null)
            {
                try
                {
                    using (var client = new HttpClient())
                    {
                        var response = await client.DeleteAsync($"{baseUrl}DeleteItemCart/{itemToDelete.Id}");
                        if (response.IsSuccessStatusCode)
                        {
                            myCart.Remove(itemToDelete);
                            lstCartItems.ItemsSource = null;
                            lstCartItems.ItemsSource = myCart;
                            UpdateSummary();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not remove item: " + ex.Message);
                }
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService != null)
                this.NavigationService.Navigate(new CatalogPage());
        }
    }
}