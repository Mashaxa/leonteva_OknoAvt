using leonteva_OknoAvt.Services;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Windows.Threading;

namespace leonteva_OknoAvt.Pages
{
    public partial class Autho : Page
    {
        private int click;
        private int failedAttempts = 0;
        private DispatcherTimer timer = new DispatcherTimer();
        private int blockTime = 10;

        public Autho()
        {
            InitializeComponent();
            click = 0;
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }

        private void btnEnterGuest_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Pages.guestPage());
        }

        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            if (!btnEnter.IsEnabled) return;//если заблочено

            click++;
            string login = txtLogin.Text.Trim();
            string password = pswbPassword.Password.Trim();

            bool isPasswordCorrect = AuthHelper.VerifyPassword(login, password);
            User user = AuthHelper.FindUserByLogin(login);

            if (click == 1)
            {
                if (user != null && isPasswordCorrect)
                {
                    SuccessLogin(user);
                }
                else
                {
                    FailedLogin();
                }
            }
            else if (click > 1)
            {
                if (user != null && isPasswordCorrect && txtboxCaptcha.Text == txtBlockCaptcha.Text)
                {
                    SuccessLogin(user);
                }
                else
                {
                    FailedLogin();
                }
            }
        }

        private void SuccessLogin(User user)
        {
            MessageBox.Show($"Вы вошли как: {user.role}");
            failedAttempts = 0;
            click = 0;
            NavigationService.Navigate(new Client(user));
        }

        private void FailedLogin()
        {
            failedAttempts++;
            MessageBox.Show("Неверные данные!");

            if (failedAttempts >= 3)
            {
                BlockEverything();
            }
            else
            {
                ShowCaptcha();
            }
        }

        private void BlockEverything()
        {
            txtLogin.IsEnabled = false;//блокнуть
            pswbPassword.IsEnabled = false;
            btnEnter.IsEnabled = false;
            btnEnterGuest.IsEnabled = false;
            txtTimer.Visibility = Visibility.Visible;//видимость тайм
            txtTimer.Text = blockTime.ToString();
            txtTimer.Foreground = System.Windows.Media.Brushes.Red;

            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            blockTime--;
            txtTimer.Text = blockTime.ToString();

            if (blockTime <= 0)
            {
                timer.Stop(); //разблок
                txtTimer.Visibility = Visibility.Collapsed;
                txtLogin.IsEnabled = true;
                pswbPassword.IsEnabled = true;
                btnEnter.IsEnabled = true;
                btnEnterGuest.IsEnabled = true;
                failedAttempts = 0;//сброс
                blockTime = 10;
            }
        }

        private void ShowCaptcha()
        {
            txtBlockCaptcha.Visibility = Visibility.Visible;
            txtboxCaptcha.Visibility = Visibility.Visible;
            txtBlockCaptcha.Text = CaptchaGenerator.GenerateCaptchaText(6);
        }
    }
}