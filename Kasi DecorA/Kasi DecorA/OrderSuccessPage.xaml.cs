using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace Kasi_DecorA
{
    public partial class OrderSuccessPage : Page
    {
        public OrderSuccessPage(string shippingTime)
        {
            InitializeComponent();

            DateTime orderDate = DateTime.Now;

            int shippingDays = ExtractDays(shippingTime);
            DateTime estimatedArrival = orderDate.AddDays(shippingDays);

            lblOrderDate.Text = $"Order date: {orderDate:dd/MM/yyyy}";
            lblEstimatedArrival.Text = $"Estimated arrival date: {estimatedArrival:dd/MM/yyyy}";
        }

        private int ExtractDays(string shippingTime)
        {
            if (string.IsNullOrWhiteSpace(shippingTime))
                return 0;

            Match match = Regex.Match(shippingTime, @"\d+");

            if (match.Success && int.TryParse(match.Value, out int days))
                return days;

            return 0;
        }

        private void ContinueShopping_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CatalogPage());
        }
    }
}