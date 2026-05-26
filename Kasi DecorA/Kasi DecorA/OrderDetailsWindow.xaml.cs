using Model;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace Kasi_DecorA
{
    public partial class OrderDetailsWindow : Window
    {
        private Order _order;
        private string baseUrl = "http://localhost:5075/api/Controllers/";

        private List<ItemCart> _orderItems = new List<ItemCart>();

        public List<ItemCart> ReorderItems { get; private set; } = new List<ItemCart>();

        public OrderDetailsWindow(Order selectedOrder)
        {
            InitializeComponent();

            _order = selectedOrder;

            LoadOrderData();
        }

        private async void LoadOrderData()
        {
            lblOrderId.Text = $"ORDER ID: #{_order.Id}";
            lblDate.Text = $"DATE: {_order.OrderDate:dd/MM/yyyy HH:mm}";
            lblPaymentInfo.Text = "Paid with card: ****";

            try
            {
                using (var client = new HttpClient())
                {
                    _orderItems =
                        await client.GetFromJsonAsync<List<ItemCart>>($"{baseUrl}ItemCartByOrder/{_order.Id}");

                    if (_orderItems != null)
                    {
                        lstOrderItems.ItemsSource = _orderItems;

                        double total = 0;

                        foreach (var item in _orderItems)
                        {
                            if (item.Item != null &&
                                double.TryParse(item.Item.Price, out double price) &&
                                int.TryParse(item.Amount, out int amount))
                            {
                                total += price * amount;
                            }
                        }

                        lblTotal.Text = $"{total:N2} ₪";
                    }
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Could not load order items: " + ex.Message);
            }
        }

        private void OrderAgain_Click(object sender, RoutedEventArgs e)
        {
            if (_orderItems == null || _orderItems.Count == 0)
            {
                MessageBox.Show("This order has no items.");
                return;
            }

            ReorderItems = _orderItems.Select(oldItem => new ItemCart
            {
                Item = oldItem.Item,
                Customer = GlobalData.ConnectedCustomer,
                Amount = oldItem.Amount,
                Color = oldItem.Color,
                Pattern = oldItem.Pattern,
                Lettering = oldItem.Lettering,
                Order = null
            }).ToList();

            this.DialogResult = true;
            this.Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}