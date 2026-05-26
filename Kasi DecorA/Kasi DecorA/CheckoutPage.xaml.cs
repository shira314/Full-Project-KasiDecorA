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
    public partial class CheckoutPage : Page
    {
        private string baseUrl = "http://localhost:5075/api/Controllers/";
        private List<ItemCart> _myItems;

        private double _itemsTotal = 0;
        private double _shippingCost = 0;
        private string _shippingTime = "";
        private bool _isVip = false;
        private double _discount = 0;

        private bool _cardVerified = false;
        private Payment _selectedPayment = null;
        private bool _freeShippingCouponApplied = false;

        public CheckoutPage(List<ItemCart> items)
        {
            InitializeComponent();

            _myItems = items;
            lstOrderSummary.ItemsSource = _myItems;

            CalculateSummary();
            LoadPaymentCards();

            this.Loaded += CheckoutPage_Loaded;
        }

        private void CheckoutPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadPaymentCards();
        }

        private async void LoadPaymentCards()
        {
            try
            {
                if (GlobalData.ConnectedCustomer == null)
                {
                    MessageBox.Show("No customer connected.");
                    return;
                }

                using (var client = new HttpClient())
                {
                    var allCards = await client.GetFromJsonAsync<List<Payment>>($"{baseUrl}PaymentSelector");

                    if (allCards == null)
                    {
                        MessageBox.Show("No cards returned from server.");
                        return;
                    }

                    var customerCards = allCards
                        .Where(c => c.Customer != null &&
                                    c.Customer.Id == GlobalData.ConnectedCustomer.Id)
                        .ToList();

                    cmbCards.ItemsSource = null;
                    cmbCards.ItemsSource = customerCards;

                    if (customerCards.Count > 0)
                    {
                        cmbCards.SelectedIndex = 0;
                        lblCardStatus.Text = "Card not verified";
                    }
                    else
                    {
                        lblCardStatus.Text = "No payment cards found";
                        MessageBox.Show("No cards found for this customer. Please add a card in your profile.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Payment cards error: " + ex.Message);
            }
        }

        private async void CalculateSummary()
        {
            _itemsTotal = 0;
            _shippingCost = 0;
            _shippingTime = "";
            _discount = 0;
            _isVip = false;

            foreach (var cartItem in _myItems)
            {
                if (cartItem.Item != null &&
                    double.TryParse(cartItem.Item.Price, out double price) &&
                    int.TryParse(cartItem.Amount, out int qty))
                {
                    _itemsTotal += price * qty;
                }
            }

            lblSubtotal.Text = $"{_itemsTotal:N2} ₪";

            try
            {
                using (var client = new HttpClient())
                {
                    var response = await client.GetAsync($"{baseUrl}ShippingAreasSelector");

                    if (response.IsSuccessStatusCode)
                    {
                        var allShipping = await response.Content.ReadFromJsonAsync<List<ShippingAreas>>();

                        var relevantShipping = allShipping.FirstOrDefault(s =>
                            s.Country != null &&
                            GlobalData.ConnectedCustomer != null &&
                            GlobalData.ConnectedCustomer.Country != null &&
                            s.Country.Id == GlobalData.ConnectedCustomer.Country.Id);

                        if (relevantShipping != null)
                        {
                            double.TryParse(relevantShipping.ShippingPrice, out _shippingCost);
                            _shippingTime = relevantShipping.ShippingTime;

                            lblShippingCost.Text = $"{_shippingCost:N2} ₪";
                            lblShippingTime.Text = $"Delivery in: {_shippingTime}";
                        }
                        else
                        {
                            lblShippingCost.Text = "0.00 ₪";
                            lblShippingTime.Text = "Delivery time unavailable";
                        }
                    }

                    var subs = await client.GetFromJsonAsync<List<SubscriptionCustomer>>(
                        $"{baseUrl}SubscriptionCustomerSelector");

                    if (subs != null && GlobalData.ConnectedCustomer != null)
                    {
                        _isVip = subs.Any(s => s.Id == GlobalData.ConnectedCustomer.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Summary Calc Error: " + ex.Message);
            }

            if (_isVip)
            {
                _discount = _itemsTotal * 0.10;

                vipDiscountPanel.Visibility = Visibility.Visible;
                lblVipDiscount.Text = $"-{_discount:N2} ₪";
            }
            else
            {
                _discount = 0;

                vipDiscountPanel.Visibility = Visibility.Collapsed;
            }

            double finalShippingCost = _shippingCost;

            if (_freeShippingCouponApplied)
            {
                finalShippingCost = 0;
                lblShippingCost.Text = "Free";
                lblCouponStatus.Text = "Coupon applied successfully - free shipping!";
            }

            lblFinalPrice.Text = $"{(_itemsTotal + finalShippingCost - _discount):N2} ₪";
        }

        private void ApplyCoupon_Click(object sender, RoutedEventArgs e)
        {
            string coupon = txtCouponCode.Text.Trim().ToUpper();

            if (coupon == "KASIFREE")
            {
                _freeShippingCouponApplied = true;

                lblShippingCost.Text = "Free";
                lblCouponStatus.Text = "Coupon applied successfully - free shipping!";

                double finalPrice = _itemsTotal - _discount;
                lblFinalPrice.Text = $"{finalPrice:N2} ₪";
            }
            else
            {
                _freeShippingCouponApplied = false;

                lblCouponStatus.Text = "Invalid coupon code";
                lblCouponStatus.Foreground = System.Windows.Media.Brushes.Red;

                CalculateSummary();
            }
        }
        private void cmbCards_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _cardVerified = false;
            _selectedPayment = cmbCards.SelectedItem as Payment;

            lblCardStatus.Text = "Card not verified";
            lblCardStatus.Foreground = System.Windows.Media.Brushes.Gray;
        }

        private void VerifyCard_Click(object sender, RoutedEventArgs e)
        {
            Payment selectedPayment = cmbCards.SelectedItem as Payment;

            if (selectedPayment == null)
            {
                MessageBox.Show("Please choose a payment card first.");
                return;
            }

            bool approved = AskForCvv(selectedPayment);

            if (approved)
            {
                _selectedPayment = selectedPayment;
                _cardVerified = true;

                lblCardStatus.Text = "Card verified successfully";
                lblCardStatus.Foreground = System.Windows.Media.Brushes.Green;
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

                if (selectedPayment != null && cvv == selectedPayment.Backdigits)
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

        private async void ConfirmOrder_Click(object sender, RoutedEventArgs e)
        {
            if (GlobalData.ConnectedCustomer == null || GlobalData.ConnectedCustomer.Id <= 0)
            {
                MessageBox.Show("No valid connected customer. Please log in again.");
                return;
            }

            if (_myItems == null || _myItems.Count == 0)
            {
                MessageBox.Show("Your cart is empty.");
                return;
            }

            if (cmbCards.SelectedItem == null)
            {
                MessageBox.Show("Please choose a payment card.");
                return;
            }

            if (!_cardVerified)
            {
                MessageBox.Show("Please verify your card digits before placing the order.");
                return;
            }

            try
            {
                using (var client = new HttpClient())
                {
                    Order newOrder = new Order
                    {
                        Customer = GlobalData.ConnectedCustomer,
                        OrderDate = DateTime.Now
                    };

                    var response = await client.PostAsJsonAsync($"{baseUrl}InsertOrder", newOrder);

                    if (response.IsSuccessStatusCode)
                    {
                        var createdOrder = await response.Content.ReadFromJsonAsync<Order>();

                        if (createdOrder == null || createdOrder.Id <= 0)
                        {
                            MessageBox.Show("Order was created, but order details were not returned correctly.");
                            return;
                        }

                        foreach (var cartItem in _myItems)
                        {
                            cartItem.Order = createdOrder;
                            cartItem.Customer = GlobalData.ConnectedCustomer;

                            HttpResponseMessage itemResponse;

                            if (cartItem.Id > 0)
                            {
                                
                                itemResponse = await client.PutAsync(
                                    $"{baseUrl}ConnectItemToOrder/{cartItem.Id}/{createdOrder.Id}",
                                    null
                                );
                            }
                            else
                            {
                                
                                itemResponse = await client.PostAsJsonAsync(
                                    $"{baseUrl}InsertItemCart",
                                    cartItem
                                );
                            }

                            if (!itemResponse.IsSuccessStatusCode)
                            {
                                string error = await itemResponse.Content.ReadAsStringAsync();
                                MessageBox.Show("Failed to save order item:\n" + error);
                                return;
                            }
                        }

                        NavigationService.Navigate(new OrderSuccessPage(_shippingTime));
                    }
                    else
                    {
                        MessageBox.Show("Failed to place order. Status: " + response.StatusCode);
                    }
                }
            }
            catch (Exception ex)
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