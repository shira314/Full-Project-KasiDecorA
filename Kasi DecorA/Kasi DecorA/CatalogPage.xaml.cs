using Model;
using MyService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Kasi_DecorA
{
    public partial class CatalogPage : Page
    {
        ApiService api = new ApiService();
        ItemsList fullInventory = new ItemsList();
        private DispatcherTimer couponTimer;

        public CatalogPage()
        {
            InitializeComponent();
            couponTimer = new DispatcherTimer();
            couponTimer.Interval = TimeSpan.FromSeconds(10);
            couponTimer.Tick += CouponTimer_Tick;
            couponTimer.Start();
            LoadCatalogData();
            this.Loaded += CatalogPage_Loaded;
        }
        private void CouponTimer_Tick(object sender, EventArgs e)
        {
            couponTimer.Stop();

            CouponToast.Visibility = Visibility.Visible;

            DispatcherTimer hideTimer = new DispatcherTimer();
            hideTimer.Interval = TimeSpan.FromSeconds(25);
            hideTimer.Tick += (s, args) =>
            {
                hideTimer.Stop();
                CouponToast.Visibility = Visibility.Collapsed;
            };
            hideTimer.Start();
        }
        private void CloseCoupon_Click(object sender, RoutedEventArgs e)
        {
            CouponToast.Visibility = Visibility.Collapsed;
        }
        private void CatalogPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (GlobalData.ConnectedCustomer != null)
            {
                txtWelcomeTitle.Text = $"HI, {GlobalData.ConnectedCustomer.UserName.ToUpper()}";
                LoadSmallProfileImage();
            }
        }
        private void LoadSmallProfileImage()
        {
            var user = GlobalData.ConnectedCustomer;

            if (user == null || string.IsNullOrWhiteSpace(user.ProfilePicture))
            {
                ellipseProfile.Fill = Brushes.Pink;
                return;
            }

            string fullPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                user.ProfilePicture.TrimStart('/').Replace("/", "\\")
            );

            if (File.Exists(fullPath))
            {
                ellipseProfile.Fill = new ImageBrush
                {
                    ImageSource = new BitmapImage(new Uri(fullPath)),
                    Stretch = Stretch.UniformToFill
                };
            }
            else
            {
                ellipseProfile.Fill = Brushes.Pink;
            }
        }
        private async void LoadCatalogData()
        {
            try
            {
                if (GlobalData.ConnectedCustomer != null)
                {
                    txtWelcomeTitle.Text = $"HI, {GlobalData.ConnectedCustomer.UserName.ToUpper()}";
                    LoadSmallProfileImage();
                }

               
                var categories = await api.GetAllCategories();
                if (categories != null)
                {
                    lstCategories.ItemsSource = categories;
                }

                
                var items = await api.GetAllItems();
                if (items != null)
                {
                    fullInventory = items;

                    
                    if (categories != null && categories.Count > 0)
                    {
                        
                        lstCategories.SelectedIndex = 0;

                        
                        FilterProductsByCategory(categories[0]);
                    }
                    else
                    {
                        
                        productsControl.ItemsSource = fullInventory;
                    }
                }
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        
        private void FilterProductsByCategory(Categories selectedCat)
        {
            if (fullInventory != null)
            {
                var filtered = fullInventory.Where(x => x.Category != null && x.Category.Id == selectedCat.Id).ToList();
                productsControl.ItemsSource = filtered;
            }
        }

        
        private void Category_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstCategories.SelectedItem is Categories selectedCat)
            {
                FilterProductsByCategory(selectedCat);
            }
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService != null)
            {
                this.NavigationService.Navigate(new ProfilePage());
            }
        }

      
           private void Cart_Click(object sender, RoutedEventArgs e)
        {
            
            NavigationService.Navigate(new CartPage());
        }
        

        private void ProductDetail_Click(object sender, RoutedEventArgs e)
        {
            
            if (((Button)sender).DataContext is Items selectedItem)
            {
                ProductDetailWindow detailWin = new ProductDetailWindow(selectedItem);
                if (detailWin.ShowDialog() == true)
                {
                    
                }
            }
        }
    }
}