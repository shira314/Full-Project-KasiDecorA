using System;
using System.Collections.Generic;
using System.Linq; 
using System.Net.Http;
using System.Net.Http.Json; 
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Model;
using Kasi_DecorA;


namespace Kasi_DecorA
{
    public partial class LoginFormPage : Page
    {
        private bool isPasswordVisible = false;
        private static readonly HttpClient client = new HttpClient(new HttpClientHandler()
        {
            
            ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
        });

        
        private const string BaseApiUrl = "http://localhost:5075/api/";

        public LoginFormPage()
        {
            InitializeComponent();
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            
            string username = UsernameTextBox.Text;
            string password = isPasswordVisible
                ? VisiblePasswordTextBox.Text
                : HiddenPasswordBox.Password;

           
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter username and password");
                return;
            }

            try
            {
                
                var customerList = await client.GetFromJsonAsync<List<Customer>>(BaseApiUrl + "Controllers/CustomerSelector");

                if (customerList != null)
                {
                   
                    var existingUser = customerList.FirstOrDefault(c =>
                        c.UserName == username &&
                        c.CustomerPassword == password);

                   
                    if (existingUser != null)
                    {
                        GlobalData.ConnectedCustomer = existingUser;

                       
                        await GlobalData.RefreshCustomerData();

                        this.NavigationService.Navigate(new CatalogPage());
                    }
                    
                }
            }
            catch (Exception ex)
            {
               
                MessageBox.Show("Connection to server failed: " + ex.Message);
            }
        }

        private void TogglePasswordVisibility_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;

            if (isPasswordVisible)
            {
                HiddenPasswordBox.Password = VisiblePasswordTextBox.Text;
                VisiblePasswordTextBox.Visibility = Visibility.Collapsed;
                HiddenPasswordBox.Visibility = Visibility.Visible;
                isPasswordVisible = false;

                if (btn != null) btn.Content = "👁";
            }
            else
            {
                VisiblePasswordTextBox.Text = HiddenPasswordBox.Password;
                HiddenPasswordBox.Visibility = Visibility.Collapsed;
                VisiblePasswordTextBox.Visibility = Visibility.Visible;
                isPasswordVisible = true;

                if (btn != null) btn.Content = "🙈";
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}
