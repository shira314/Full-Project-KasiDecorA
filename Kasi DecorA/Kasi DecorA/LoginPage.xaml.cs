using System.Windows;
using System.Windows.Controls;

namespace Kasi_DecorA
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginFormPage());
        }

        private void AdminLogin_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AdminLoginFormPage());
        }

        private void SignUp_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new SignUpPage());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
            {
                this.NavigationService.GoBack();
            }
            else
            {
                this.NavigationService.Navigate(new OpeningPage());
            }
        }
    }
}




