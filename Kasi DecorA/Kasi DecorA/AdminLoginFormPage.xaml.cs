using Model;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;

namespace Kasi_DecorA
{
    public partial class AdminLoginFormPage : Page
    {
        private string baseUrl = "http://localhost:5075/api/Controllers/";

        public AdminLoginFormPage()
        {
            InitializeComponent();
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            string userName = txtUserName.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            try
            {
                using (var client = new HttpClient())
                {
                    var response = await client.GetAsync($"{baseUrl}AdminSelector");

                    if (response.IsSuccessStatusCode)
                    {
                        var admins = await response.Content.ReadFromJsonAsync<List<Admin>>();

                        Admin foundAdmin = admins.FirstOrDefault(a =>
                            a.AdminUserName == userName &&
                            a.AdminPassword == password);

                        if (foundAdmin != null)
                        {
                            MessageBox.Show("Admin login successful!");

                            NavigationService.Navigate(new AdminPage());
                        }
                        else
                        {
                            MessageBox.Show("Incorrect username or password.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Could not connect to server.");
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}