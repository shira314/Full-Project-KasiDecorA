using Model;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.IO;
using System.Windows.Media.Imaging;

namespace Kasi_DecorA
{
    public partial class ProductDetailWindow : Window
    {
        private Items _item;
        private string baseUrl = "http://localhost:5075/api/Controllers/";

        public ProductDetailWindow(Items selectedItem)
        {
            InitializeComponent();
            _item = selectedItem;
            PopulateDetails();
            LoadOptions();
        }

        private void PopulateDetails()
        {
            txtName.Text = _item.ProductName;
            txtPrice.Text = $"{_item.Price} ₪";
            txtDescription.Text = _item.Description;

            if (!string.IsNullOrWhiteSpace(_item.Picture))
            {
                string relativePath = _item.Picture.TrimStart('/').Replace("/", "\\");
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);

                if (File.Exists(fullPath))
                {
                    imgProduct.Source = new BitmapImage(new Uri(fullPath));
                }
            }
        }

        private async void LoadOptions()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var colors = await client.GetFromJsonAsync<List<ItemColor>>($"{baseUrl}ItemColorSelector");
                    var patterns = await client.GetFromJsonAsync<List<ItemPattern>>($"{baseUrl}ItemPatternSelector");

                    cmbColors.ItemsSource = colors;
                    cmbPatterns.ItemsSource = patterns;

                    if (cmbColors.Items.Count > 0) cmbColors.SelectedIndex = 0;
                    if (cmbPatterns.Items.Count > 0) cmbPatterns.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading options: " + ex.Message);
            }
        }

        private async void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedColor = cmbColors.SelectedItem as ItemColor;
                var selectedPattern = cmbPatterns.SelectedItem as ItemPattern;
                string amount = txtAmount.Text;
                string lettering = txtLettering.Text;

                if (selectedColor == null || selectedPattern == null)
                {
                    MessageBox.Show("Please select a color and pattern! 🐾");
                    return;
                }

                using (var client = new HttpClient())
                {
                    
                    var allCartItems =
                        await client.GetFromJsonAsync<List<ItemCart>>
                        ($"{baseUrl}ItemCartByCustomer/{GlobalData.ConnectedCustomer.Id}");

                    
                    var existingItem = allCartItems.FirstOrDefault(x =>
                        x.Item != null &&
                        x.Item.Id == _item.Id &&

                        x.Color != null &&
                        x.Color.Id == selectedColor.Id &&

                        x.Pattern != null &&
                        x.Pattern.Id == selectedPattern.Id &&

                        (x.Lettering ?? "") == (lettering ?? "") &&

                        x.Order == null
                    );

                   
                    if (existingItem != null)
                    {
                        int oldAmount = int.Parse(existingItem.Amount);
                        int newAmount = int.Parse(amount);

                        existingItem.Amount = (oldAmount + newAmount).ToString();

                        var updateResponse =
                            await client.PutAsJsonAsync($"{baseUrl}UpdateItemCart", existingItem);

                        if (updateResponse.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Cart updated successfully! ✨");
                            this.DialogResult = true;
                            this.Close();
                        }
                        else
                        {
                            string errorDetails = await updateResponse.Content.ReadAsStringAsync();

                            MessageBox.Show($"Failed to update cart:\n{errorDetails}");
                        }
                    }

                   
                    else
                    {
                        ItemCart newCartItem = new ItemCart
                        {
                            Item = _item,
                            Customer = GlobalData.ConnectedCustomer,
                            Color = selectedColor,
                            Pattern = selectedPattern,
                            Amount = amount,
                            Lettering = lettering,
                            Order = null
                        };

                        var response =
                            await client.PostAsJsonAsync($"{baseUrl}InsertItemCart", newCartItem);

                        if (response.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Added to cart successfully! ✨");

                            this.DialogResult = true;
                            this.Close();
                        }
                        else
                        {
                            string errorDetails = await response.Content.ReadAsStringAsync();

                            MessageBox.Show($"Failed to add:\n{errorDetails}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Error: " + ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}