using leonteva_OknoAvt.Services;
using System.Windows.Controls;

namespace leonteva_OknoAvt.Pages
{
    public partial class Client : Page
    {
        private User currentUser;
        private string userRole;

        public Client(User user, string role)
        {
            InitializeComponent();
            currentUser = user;
            userRole = role;
        }
    }
}