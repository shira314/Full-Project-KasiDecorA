using Microsoft.Web.WebView2.Core;
using System;
using System.IO;
using System.Windows;

namespace Kasi_DecorA
{
    public partial class MapWindow : Window
    {
        public string SelectedAddress { get; set; }

        private string _countryFromDb;
        private string _mapCountry;

        public MapWindow(string countryFromDb)
        {
            InitializeComponent();

            _countryFromDb = countryFromDb;
            _mapCountry = ConvertCountryName(_countryFromDb);

            Loaded += MapWindow_Loaded;
            btnUseAddress.Click += BtnUseAddress_Click;
            btnSearchAddress.Click += BtnSearchAddress_Click;
        }

        private async void MapWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await mapView.EnsureCoreWebView2Async();

            string htmlPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "MapFiles",
                "map.html"
            );

            mapView.Source = new Uri(htmlPath);

            mapView.CoreWebView2.WebMessageReceived += CoreWebView2_WebMessageReceived;

            mapView.NavigationCompleted += async (s, args) =>
            {
                string safeCountry = _mapCountry.Replace("'", "\\'");
                await mapView.ExecuteScriptAsync($"setCountry('{safeCountry}')");
            };
        }

        private string ConvertCountryName(string dbCountry)
        {
            if (string.IsNullOrWhiteSpace(dbCountry))
                return "Israel";

            dbCountry = dbCountry.Trim();

            switch (dbCountry.ToUpper())
            {
                case "IL":
                case "ISR":
                case "ISRAEL":
                case "ישראל":
                    return "Israel";

                case "US":
                case "USA":
                case "UNITED STATES":
                case "UNITED STATES OF AMERICA":
                case "ארצות הברית":
                    return "United States";

                case "UK":
                case "GB":
                case "UNITED KINGDOM":
                case "בריטניה":
                    return "United Kingdom";

                case "FR":
                case "FRANCE":
                case "צרפת":
                    return "France";

                case "IT":
                case "ITALY":
                case "איטליה":
                    return "Italy";

                case "ES":
                case "SPAIN":
                case "ספרד":
                    return "Spain";

                case "DE":
                case "GERMANY":
                case "גרמניה":
                    return "Germany";

                default:
                    return dbCountry;
            }
        }

        private void CoreWebView2_WebMessageReceived(
            object sender,
            CoreWebView2WebMessageReceivedEventArgs e)
        {
            string message = e.TryGetWebMessageAsString();

            txtSelectedAddress.Text = message;
            SelectedAddress = message;
        }

        private void BtnUseAddress_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSelectedAddress.Text))
            {
                MessageBox.Show("Please choose or search for an address first.");
                return;
            }

            SelectedAddress = txtSelectedAddress.Text;
            DialogResult = true;
            Close();
        }

        private async void BtnSearchAddress_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSelectedAddress.Text))
            {
                MessageBox.Show("Please write an address to search.");
                return;
            }

            string address = txtSelectedAddress.Text.Replace("'", "\\'");

            await mapView.ExecuteScriptAsync($"searchAddress('{address}')");
        }
    }
}