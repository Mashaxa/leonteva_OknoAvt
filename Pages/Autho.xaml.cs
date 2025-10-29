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

namespace leonteva_OknoAvt.Pages
{
    public partial class Autho : Page
    {
        public Autho()
        {
            InitializeComponent();
        }
        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            // Просто переходим на страницу клиентов
            NavigationService.Navigate(new Uri("Pages/Client.xaml", UriKind.Relative));
        }
        private void btnEnterGuests_Click(object sender, RoutedEventArgs e)
        {
            // Переход на страницу клиентов
            NavigationService.Navigate(new Uri("Pages/Client.xaml", UriKind.Relative));

            ((MainWindow)Application.Current.MainWindow).btnBack.Visibility = Visibility.Visible;
        }
    }
}