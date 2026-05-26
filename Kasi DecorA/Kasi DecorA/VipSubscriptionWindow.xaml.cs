using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;

namespace Kasi_DecorA
{
    public partial class VipSubscriptionWindow : Window
    {
        
        private static readonly HttpClient client = new HttpClient();
        private const string BaseApiUrl = "http://localhost:5075/api/Controllers/";

        private bool _alreadyVip = false;

        public VipSubscriptionWindow(bool alreadyVip = false)
        {
            InitializeComponent();

            _alreadyVip = alreadyVip;

            if (_alreadyVip)
            {
                PaymentSection.Visibility = Visibility.Collapsed;
                InitialButtons.Visibility = Visibility.Visible;

                // משנה את הטקסטים בחלון
                txtVipTitle.Text = "VIP MEMBERSHIP ✨";
                txtVipDescription.Text = "You are already a VIP member. You get 10% off every order and exclusive benefits!";

                btnSubscribe.Content = "CANCEL VIP";
                btnSubscribe.Click -= Subscribe_Initial_Click;
                btnSubscribe.Click += CancelVip_Click;
            }
        }

        private async void CancelVip_Click(object sender, RoutedEventArgs e)
        {
            if (GlobalData.ConnectedCustomer == null)
            {
                MessageBox.Show("No connected customer.");
                return;
            }

            string password = Microsoft.VisualBasic.Interaction.InputBox(
                "Please enter your account password to cancel VIP:",
                "Cancel VIP",
                ""
            );

            if (password != GlobalData.ConnectedCustomer.CustomerPassword)
            {
                MessageBox.Show("Incorrect password.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to cancel your VIP membership?",
                "Cancel VIP",
                MessageBoxButton.YesNo
            );

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                var response = await client.DeleteAsync(
                    BaseApiUrl + "DeleteSubscriptionCustomer/" + GlobalData.ConnectedCustomer.Id
                );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("VIP membership cancelled successfully.");
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Could not cancel VIP:\n" + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cancel VIP error: " + ex.Message);
            }
        }

        
        private async void Subscribe_Initial_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var allPayments = await client.GetFromJsonAsync<List<Payment>>(BaseApiUrl + "PaymentSelector");

                
                var userCards = allPayments.Where(p => p.Customer.Id == GlobalData.ConnectedCustomer.Id).ToList();

                if (userCards.Count == 0)
                {
                    MessageBox.Show("No cards found. Please add a card in your profile first. 🎀");
                    return;
                }

               
                CardsComboBox.ItemsSource = userCards;
                CardsComboBox.SelectedIndex = 0;

                InitialButtons.Visibility = Visibility.Collapsed;
                PaymentSection.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading cards: " + ex.Message);
            }
        }
        private bool AskForCvv(Payment selectedPayment)
        {
            Window window = new Window
            {
                Title = "Card Verification",
                Width = 450,
                Height = 300,
                WindowStartupLocation = WindowStartupLocation.CenterScreen,
                ResizeMode = ResizeMode.NoResize,
                Background = System.Windows.Media.Brushes.White
            };

            StackPanel panel = new StackPanel
            {
                Margin = new Thickness(30)
            };

            TextBlock title = new TextBlock
            {
                Text = "Card Verification",
                FontSize = 22,
                FontWeight = FontWeights.Bold,
                TextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 0, 0, 20)
            };

            TextBlock text = new TextBlock
            {
                Text = "Please enter the 3 digits on the back of your card:",
                TextWrapping = TextWrapping.Wrap,
                FontSize = 15,
                Margin = new Thickness(0, 0, 0, 15)
            };

            PasswordBox passwordBox = new PasswordBox
            {
                MaxLength = 3,
                Height = 40,
                FontSize = 18,
                Margin = new Thickness(0, 0, 0, 25)
            };

            Button okButton = new Button
            {
                Content = "Verify",
                Height = 45,
                Background = System.Windows.Media.Brushes.Black,
                Foreground = System.Windows.Media.Brushes.White,
                FontWeight = FontWeights.Bold,
                FontSize = 15
            };

            bool approved = false;

            okButton.Click += (s, e) =>
            {
                string cvv = passwordBox.Password;

                if (cvv.Length != 3 || !cvv.All(char.IsDigit))
                {
                    MessageBox.Show("Please enter exactly 3 digits.");
                    return;
                }

                if (cvv == selectedPayment.Backdigits)
                {
                    approved = true;
                    MessageBox.Show("Card verified successfully.");
                    window.Close();
                }
                else
                {
                    MessageBox.Show("The 3 digits are incorrect.");
                }
            };

            panel.Children.Add(title);
            panel.Children.Add(text);
            panel.Children.Add(passwordBox);
            panel.Children.Add(okButton);

            window.Content = panel;
            window.ShowDialog();

            return approved;
        }

       
        private async void CompletePayment_Click(object sender, RoutedEventArgs e)
        {
            if (CardsComboBox.SelectedItem == null)
            {
                MessageBox.Show("Please select a card to proceed. 🐾");
                return;
            }
            Payment selectedCard = CardsComboBox.SelectedItem as Payment;

            if (selectedCard == null)
            {
                MessageBox.Show("Please select a valid card.");
                return;
            }

            bool verified = AskForCvv(selectedCard);

            if (!verified)
            {
                return;
            }
            try
            {
                
                if (GlobalData.ConnectedCustomer == null)
                {
                    MessageBox.Show("No connected customer found! Please log in.");
                    return;
                }

               

                SubscriptionCustomer vipUser = new SubscriptionCustomer()
                {
                    Id = GlobalData.ConnectedCustomer.Id,
                    StartDate = DateTime.Now,
                    
                    UserName = GlobalData.ConnectedCustomer.UserName,
                    Mail = GlobalData.ConnectedCustomer.Mail,
                    CustomerPassword = GlobalData.ConnectedCustomer.CustomerPassword,
                    Address = GlobalData.ConnectedCustomer.Address,
                    PhoneNumber = GlobalData.ConnectedCustomer.PhoneNumber,
                    Country = GlobalData.ConnectedCustomer.Country,
                    ProfilePicture = GlobalData.ConnectedCustomer.ProfilePicture ?? ""
                };

                string url = "http://localhost:5075/api/Controllers/InsertSubscriptionCustomer";

               
                var response = await client.PostAsJsonAsync(url, vipUser);

                if (response.IsSuccessStatusCode)
                {
                    
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Server error: " + error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}