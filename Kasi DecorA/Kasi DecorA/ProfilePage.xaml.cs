using Microsoft.Win32;
using Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;


namespace Kasi_DecorA
{
    public partial class ProfilePage : Page
    {
        private string baseUrl = "http://localhost:5075/api/Controllers/";

        public ProfilePage()
        {
            InitializeComponent();

            LoadStaticData();
            LoadProfileImage();
            FetchDynamicData();
        }

        
        private void LoadStaticData()
        {
            var user = GlobalData.ConnectedCustomer;

            if (user != null)
            {
                lblFullName.Text = user.UserName;
                lblEmail.Text = user.Mail;
                lblPhone.Text = user.PhoneNumber;

                txtAddress.Text = !string.IsNullOrEmpty(user.Address) ? user.Address : "";

                if (user.Country != null)
                {
                    lblCountry.Text = user.Country.CountryName;
                }
            }
        }

        private void LoadProfileImage()
        {
            var user = GlobalData.ConnectedCustomer;

            if (user == null || string.IsNullOrWhiteSpace(user.ProfilePicture))
            {
                imgProfileBrush.ImageSource = null;
                return;
            }

            string fullPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                user.ProfilePicture.TrimStart('/').Replace("/", "\\")
            );

            if (System.IO.File.Exists(fullPath))
            {
                imgProfileBrush.ImageSource =
                    new System.Windows.Media.Imaging.BitmapImage(new Uri(fullPath));
            }
            else
            {
                imgProfileBrush.ImageSource = null;
            }
        }

        private async void ChooseProfileImage_Click(object sender, RoutedEventArgs e)
        {
            var user = GlobalData.ConnectedCustomer;

            if (user == null)
            {
                MessageBox.Show("No customer connected.");
                return;
            }

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string sourcePath = dialog.FileName;
                    string fileName = Path.GetFileName(sourcePath);

                    string folderPath = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "Images",
                        "Profiles"
                    );

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    string destinationPath = Path.Combine(folderPath, fileName);

                    File.Copy(sourcePath, destinationPath, true);

                    string relativePath = "/Images/Profiles/" + fileName;

                    user.ProfilePicture = relativePath;
                    GlobalData.ConnectedCustomer = user;

                    imgProfileBrush.ImageSource = new BitmapImage(new Uri(destinationPath));

                    using (var client = new HttpClient())
                    {
                        var response = await client.PutAsJsonAsync($"{baseUrl}UpdateCustomer", user);

                        if (response.IsSuccessStatusCode)
                        {
                            MessageBox.Show("Profile picture updated successfully!");
                        }
                        else
                        {
                            MessageBox.Show("Failed to update profile picture.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Profile image error: " + ex.Message);
                }
            }
        }

        private async void FetchDynamicData()
        {
            var user = GlobalData.ConnectedCustomer;
            if (user == null) return;

            try
            {
                using (var client = new HttpClient())
                {
                    var allPayments = await client.GetFromJsonAsync<List<Payment>>($"{baseUrl}PaymentSelector");

                    if (allPayments != null)
                    {
                        var userCards = allPayments
                            .Where(p => p.Customer != null && p.Customer.Id == user.Id)
                            .ToList();

                        if (userCards.Any())
                        {
                            var latest = userCards.Last();
                            string lastFour = latest.CardNumber.Length > 4
                                ? latest.CardNumber.Substring(latest.CardNumber.Length - 4)
                                : latest.CardNumber;

                            lblCardInfo.Text = $"Linked Card: **** **** **** {lastFour} ({userCards.Count} cards)";
                            btnAddCard.Content = "+ ADD ANOTHER CARD";
                        }
                        else
                        {
                            lblCardInfo.Text = "No card linked yet.";
                            btnAddCard.Content = "+ ADD CARD";
                        }
                    }

                    var allSubs = await client.GetFromJsonAsync<List<SubscriptionCustomer>>($"{baseUrl}SubscriptionCustomerSelector");

                    if (allSubs != null && allSubs.Any(s => s.Id == user.Id))
                    {
                        UpdateVIPStatusUI();
                    }

                    var allOrders = await client.GetFromJsonAsync<List<Order>>($"{baseUrl}OrderSelector");

                    if (allOrders != null)
                    {
                        lstOrders.ItemsSource = allOrders
                            .Where(o => o.Customer != null && o.Customer.Id == user.Id)
                            .ToList();
                    }
                }
            }
            catch
            {
                lblCardInfo.Text = "Offline mode - data not refreshed.";
            }
        }

        private async void UpdateAddress_Click(object sender, RoutedEventArgs e)
        {
            var user = GlobalData.ConnectedCustomer;

            if (user == null)
            {
                MessageBox.Show("No connected customer.");
                return;
            }

            string countryName = "Israel";

            if (user.Country != null && !string.IsNullOrWhiteSpace(user.Country.CountryName))
            {
                countryName = user.Country.CountryName;
            }

            MapWindow mapWindow = new MapWindow(countryName);

            if (mapWindow.ShowDialog() == true)
            {
                txtAddress.Text = mapWindow.SelectedAddress;
                user.Address = mapWindow.SelectedAddress;

                try
                {
                    using (var client = new System.Net.Http.HttpClient())
                    {
                        var response = await client.PutAsJsonAsync($"{baseUrl}UpdateCustomer", user);

                        if (response.IsSuccessStatusCode)
                        {
                            GlobalData.ConnectedCustomer = user;
                            txtAddress.BorderBrush = Brushes.Pink;
                            MessageBox.Show("Address updated successfully!");
                        }
                        else
                        {
                            txtAddress.BorderBrush = Brushes.Red;
                            MessageBox.Show("Could not update address.");
                        }
                    }
                }
                catch
                {
                    txtAddress.BorderBrush = Brushes.Red;
                    MessageBox.Show("Address update failed.");
                }
            }
        }

        private void UpdateVIPStatusUI()
        {
            lblSubStatus.Text = "VIP MEMBER ✨";
            lblSubStatus.Foreground = Brushes.Pink;

            btnJoinVIP.Content = "VIP MEMBER";
            btnJoinVIP.IsEnabled = true;
            btnJoinVIP.Opacity = 1;
        }

        private async void AddCard_Click(object sender, RoutedEventArgs e)
        {
            AddCardWindow addCardWin = new AddCardWindow();

            if (addCardWin.ShowDialog() == true)
            {
                await GlobalData.RefreshCustomerData();
                FetchDynamicData();
            }
        }

        private async void JoinSub_Click(object sender, RoutedEventArgs e)
        {
            bool isVip = lblSubStatus.Text.Contains("VIP");

            VipSubscriptionWindow vipWin = new VipSubscriptionWindow(isVip);

            if (vipWin.ShowDialog() == true)
            {
                await GlobalData.RefreshCustomerData();

                lblSubStatus.Text = "Regular Member";
                lblSubStatus.Foreground = Brushes.Pink;
                btnJoinVIP.Content = "JOIN VIP CLUB";
                btnJoinVIP.IsEnabled = true;
                btnJoinVIP.Opacity = 1;

                FetchDynamicData();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        }

        private void lstOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstOrders.SelectedItem is Order selectedOrder)
            {
                OrderDetailsWindow detailsWin = new OrderDetailsWindow(selectedOrder);

                if (detailsWin.ShowDialog() == true)
                {
                    NavigationService.Navigate(new CheckoutPage(detailsWin.ReorderItems));
                }

                lstOrders.SelectedIndex = -1;
            }
        }
    }
}