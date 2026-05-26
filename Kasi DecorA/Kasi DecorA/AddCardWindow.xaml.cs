using Model;
using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace Kasi_DecorA
{
    public partial class AddCardWindow : Window
    {
        
        private string apiUrl = "http://localhost:5075/api/Controllers/InsertPayment";

        public AddCardWindow()
        {
            InitializeComponent();
        }

        private async void SaveCard_Click(object sender, RoutedEventArgs e)
        {
           
            var user = GlobalData.ConnectedCustomer;
            string missingFields = "";
            if (string.IsNullOrEmpty(user.Mail)) missingFields += "Mail, ";
            if (string.IsNullOrEmpty(user.Address)) missingFields += "Address, ";
            if (string.IsNullOrEmpty(user.CustomerPassword)) missingFields += "Password, ";

            if (missingFields != "")
            {
                MessageBox.Show("השדות הבאים חסרים ב-GlobalData: " + missingFields);
            }
           
            if (string.IsNullOrWhiteSpace(txtCardNum.Text) || txtCardNum.Text.Length < 16)
            {
                MessageBox.Show("Please enter a valid 16-digit card number. 🎀");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCVV.Text))
            {
                MessageBox.Show("Please enter your CVV.");
                return;
            }

            var newPayment = new Payment
            {
                
                Customer = GlobalData.ConnectedCustomer,
                CardNumber = txtCardNum.Text,
                Backdigits = txtCVV.Text,
                ExpirationDate = DateTime.Now.AddYears(3)
            };
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var response = await client.PostAsJsonAsync(apiUrl, newPayment);

                    if (response.IsSuccessStatusCode)
                    {
                        
                        this.DialogResult = true; 
                        this.Close();
                    }
                    else
                    {
                        string error = await response.Content.ReadAsStringAsync();
                        MessageBox.Show($"Failed to save: {response.StatusCode}\n{error}");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection error: " + ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}