using Model;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using System.IO;
using System.Windows.Media.Imaging;

namespace Kasi_DecorA
{
    public partial class AdminPage : Page
    {
        private string baseUrl = "http://localhost:5075/api/Controllers/";

        private List<Items> allItems = new List<Items>();
        private List<Categories> allCategories = new List<Categories>();

        private Items selectedItem = null;

        public AdminPage()
        {
            InitializeComponent();

            LoadCategories();
            LoadItems();
        }

        private async void LoadCategories()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var response = await client.GetAsync($"{baseUrl}CategoriesSelector");

                    if (response.IsSuccessStatusCode)
                    {
                        allCategories = await response.Content.ReadFromJsonAsync<List<Categories>>();

                        cmbCategories.ItemsSource = allCategories;

                        if (allCategories.Count > 0)
                            cmbCategories.SelectedIndex = 0;
                    }
                    else
                    {
                        MessageBox.Show("Could not load categories.");
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
        }

        private async void LoadItems()
        {
            try
            {
                using (var client = new HttpClient())
                {
                    var response = await client.GetAsync($"{baseUrl}ItemsSelector");

                    if (response.IsSuccessStatusCode)
                    {
                        allItems = await response.Content.ReadFromJsonAsync<List<Items>>();

                        lstItems.ItemsSource = null;
                        lstItems.ItemsSource = allItems;
                        lstItems.Items.Refresh();
                    }
                    else
                    {
                        MessageBox.Show("Could not load products.");
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedItem = lstItems.SelectedItem as Items;

            if (selectedItem == null)
                return;

            txtName.Text = selectedItem.ProductName;
            txtPrice.Text = selectedItem.Price;
            txtStock.Text = selectedItem.QuantityInStock;
            txtDescription.Text = selectedItem.Description;
            txtPicture.Text = selectedItem.Picture;

            if (selectedItem.Category != null)
            {
                cmbCategories.SelectedItem = allCategories.FirstOrDefault(c =>
                    c.Id == selectedItem.Category.Id);
            }

            if (!string.IsNullOrWhiteSpace(selectedItem.Picture))
            {
                string fullPath = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    selectedItem.Picture.TrimStart('/').Replace("/", "\\")
                );

                if (System.IO.File.Exists(fullPath))
                {
                    imgPreview.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(fullPath));
                }
                else
                {
                    imgPreview.Source = null;
                }
            }
            else
            {
                imgPreview.Source = null;
            }
        }

        private async void Add_Click(object sender, RoutedEventArgs e)
        {
            Categories selectedCategory = cmbCategories.SelectedItem as Categories;

            if (selectedCategory == null)
            {
                MessageBox.Show("Please choose a category.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtStock.Text))
            {
                MessageBox.Show("Please fill product name, price and stock.");
                return;
            }

            try
            {
                Items item = new Items
                {
                    ProductName = txtName.Text,
                    Price = txtPrice.Text,
                    QuantityInStock = txtStock.Text,
                    Description = txtDescription.Text,
                    Category = selectedCategory,
                    Picture = txtPicture.Text
                };

                using (var client = new HttpClient())
                {
                    var response = await client.PostAsJsonAsync($"{baseUrl}InsertItems", item);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Product added successfully!");

                        ClearFields();

                        lstItems.ItemsSource = null;
                        LoadItems();
                    }
                    else
                    {
                        MessageBox.Show("Failed to add product.");
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Add error: " + ex.Message);
            }
        }

        private async void Update_Click(object sender, RoutedEventArgs e)
        {
            if (selectedItem == null)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            Categories selectedCategory = cmbCategories.SelectedItem as Categories;

            if (selectedCategory == null)
            {
                MessageBox.Show("Please choose a category.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtStock.Text))
            {
                MessageBox.Show("Please fill product name, price and stock.");
                return;
            }

            try
            {
                selectedItem.ProductName = txtName.Text;
                selectedItem.Price = txtPrice.Text;
                selectedItem.QuantityInStock = txtStock.Text;
                selectedItem.Description = txtDescription.Text;
                selectedItem.Category = selectedCategory;
                selectedItem.Picture = txtPicture.Text;

                using (var client = new HttpClient())
                {
                    var response = await client.PutAsJsonAsync($"{baseUrl}UpdateItems", selectedItem);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Product updated successfully!");

                        LoadItems();
                    }
                    else
                    {
                        MessageBox.Show("Failed to update product.");
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message);
            }
        }

        private async void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedItem == null)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to delete this product?",
                "Delete Product",
                MessageBoxButton.YesNo);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                using (var client = new HttpClient())
                {
                    var response = await client.DeleteAsync($"{baseUrl}DeleteItem/{selectedItem.Id}");

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Product deleted successfully!");

                        ClearFields();
                        lstItems.ItemsSource = null;
                        LoadItems();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete product.");
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Delete error: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtPrice.Text = "";
            txtStock.Text = "";
            txtDescription.Text = "";

            if (allCategories.Count > 0)
                cmbCategories.SelectedIndex = 0;

            selectedItem = null;
            lstItems.SelectedItem = null;
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }

        private void ChooseProductImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() == true)
            {
                string sourcePath = dialog.FileName;
                string fileName = Path.GetFileName(sourcePath);

                string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "Products");

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                string destinationPath = Path.Combine(folderPath, fileName);

                File.Copy(sourcePath, destinationPath, true);

                string relativePath = "/Images/Products/" + fileName;

                txtPicture.Text = relativePath;

                imgPreview.Source = new BitmapImage(new Uri(destinationPath));
            }
        }
    }
}