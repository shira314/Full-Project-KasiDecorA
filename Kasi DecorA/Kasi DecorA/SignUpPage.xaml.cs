using Model;

using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;

namespace Kasi_DecorA
{
    public partial class SignUpPage : Page
    {
        private bool isPasswordVisible = false;
        private static readonly HttpClient client = new HttpClient();
        private const string BaseApiUrl = "http://localhost:5075/api/";

        public SignUpPage()
        {
            InitializeComponent();
            LoadCountries();
        }

        private async void LoadCountries()
        {
            try
            {
                var countries = await client.GetFromJsonAsync<List<Countries>>(BaseApiUrl + "Controllers/CountriesSelector");
                if (countries != null)
                {
                    CountryComboBox.ItemsSource = countries;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading countries: " + ex.Message);
            }
        }

        private async void SignIn_Click(object sender, RoutedEventArgs e)
        {
            // 1. בדיקת שדות חובה
            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text) || CountryComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please fill all fields and select a country.");
                return;
            }

            string password = isPasswordVisible ? VisiblePasswordTextBox.Text : HiddenPasswordBox.Password;

            
            Customer newCustomer = new Customer()
            {
                Id = 0,
                UserName = UsernameTextBox.Text,
                CustomerPassword = password,
                Mail = EmailTextBox.Text,
                PhoneNumber = PhoneTextBox.Text,
                Address = "Default Address",
                Country = (Countries)CountryComboBox.SelectedItem,
                ProfilePicture = ""
            };

            try
            {
                
                HttpResponseMessage response = await client.PostAsJsonAsync(BaseApiUrl + "Controllers/InsertCustomer", newCustomer);

                if (response.IsSuccessStatusCode)
                {
                    

                   
                    GlobalData.ConnectedCustomer = newCustomer;

                    
                    await GlobalData.RefreshCustomerData();

                    MessageBox.Show($"Welcome, {GlobalData.ConnectedCustomer.UserName}! Your account has been created.");

                   
                    this.NavigationService.Navigate(new CatalogPage());
                }
                else
                {
                    string errorDetail = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Server Error: " + response.StatusCode + "\nDetails: " + errorDetail);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Exception: " + ex.Message);
            }
        }

        private void TogglePasswordVisibility_Click(object sender, RoutedEventArgs e)
        {
            if (isPasswordVisible)
            {
                HiddenPasswordBox.Password = VisiblePasswordTextBox.Text;
                VisiblePasswordTextBox.Visibility = Visibility.Collapsed;
                HiddenPasswordBox.Visibility = Visibility.Visible;
                isPasswordVisible = false;
            }
            else
            {
                VisiblePasswordTextBox.Text = HiddenPasswordBox.Password;
                HiddenPasswordBox.Visibility = Visibility.Collapsed;
                VisiblePasswordTextBox.Visibility = Visibility.Visible;
                isPasswordVisible = true;
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack) NavigationService.GoBack();
        }
    }
}
