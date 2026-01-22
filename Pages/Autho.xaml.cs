using leonteva_OknoAvt.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace leonteva_OknoAvt.Pages
{
    public partial class Autho : Page
    {
        private int click;

        public Autho()
        {
            InitializeComponent();
            click = 0;
            HideCaptcha(); // скрыть капчу при загрузке
        }

        private void btnEnterGuest_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Client(null, "Гость"));
        }

        private void GenerateCaptcha()
        {
            txtBlockCaptcha.Visibility = Visibility.Visible;
            txtboxCaptcha.Visibility = Visibility.Visible;
            txtBlockCaptcha.Text = CaptchaGenerator.GenerateCaptchaText(6);
            txtBlockCaptcha.TextDecorations = TextDecorations.Strikethrough;
        }

        private void HideCaptcha()
        {
            txtBlockCaptcha.Visibility = Visibility.Collapsed;
            txtboxCaptcha.Visibility = Visibility.Collapsed;
        }

        private void ClearFields()
        {
            txtLogin.Clear();
            pswbPassword.Clear();
            txtboxCaptcha.Clear();
        }
        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            click++;
            string login = txtLogin.Text.Trim();
            string password = pswbPassword.Password.Trim();

            bool isPasswordCorrect = AuthHelper.VerifyPassword(login, password);
            User user = AuthHelper.FindUserByLogin(login);

            if (click == 1)
            {
                if (user != null && isPasswordCorrect)
                {
                    MessageBox.Show($"Вы вошли как: {user.role}");
                    LoadPage(user.role, user);
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!");
                    pswbPassword.Clear();
                    GenerateCaptcha();
                }
            }
            else if (click > 1)
            {
                if (user != null && isPasswordCorrect && txtboxCaptcha.Text == txtBlockCaptcha.Text)
                {
                    MessageBox.Show($"Вы вошли как: {user.role}");
                    LoadPage(user.role, user);
                }
                else
                {
                    MessageBox.Show("Проверьте данные и капчу!");
                    ClearFields();
                    GenerateCaptcha();
                }
            }
        }
        private void LoadPage(string role, User user)
        {
            click = 0;
            ClearFields();
            HideCaptcha();

            switch (role.ToLower())
            {
                case "клиент":
                case "client":
                    NavigationService.Navigate(new Client(user, role));
                    break;
                case "администратор":
                case "admin":
                    MessageBox.Show("Администраторская панель в разработке");
                    break;
                case "менеджер":
                case "manager":
                    MessageBox.Show("Панель менеджера в разработке");
                    break;
                default:
                    MessageBox.Show($"Роль '{role}' не поддерживается");
                    break;
            }
        }
    }
}