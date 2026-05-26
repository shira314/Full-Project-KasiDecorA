using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kasi_DecorA
{
    
    public partial class OpeningPage : Page
    {
        public OpeningPage()
        {
            InitializeComponent();
        }
        private void ShopNow_Click(object sender, RoutedEventArgs e)
        {
            // מעבר לעמוד הלוגין
            NavigationService.Navigate(new LoginPage());
        }
    }
}
