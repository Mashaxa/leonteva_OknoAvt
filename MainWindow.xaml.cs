using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace leonteva_OknoAvt
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new Pages.Autho());
        }

        // Обработчик для кнопки "Назад"
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }
        private void MainFrame_NavigationStopped(object sender, NavigationEventArgs e)
        {
            // Показываем кнопку "Назад" только если есть куда возвращаться
            btnBack.Visibility = MainFrame.CanGoBack ? Visibility.Visible : Visibility.Hidden;
        }
    }
}