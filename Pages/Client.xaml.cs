using leonteva_OknoAvt.Services;
using System.Windows.Controls;

namespace leonteva_OknoAvt.Pages
{
    public partial class Client : Page
    {
        private User currentUser;
        private string userRole;

        public Client(User user)
        {
            InitializeComponent();
            currentUser = user;
            userRole = user.role;
        }
    }
}