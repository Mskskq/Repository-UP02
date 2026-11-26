using BookShop.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BookShop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private BookShopContext _dataBase = new BookShopContext();

        private void AutificationButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ChekedInputs()) MessageBox.Show("Заполните поля корректно");

            User user = _dataBase.Users.Include(x=> x.Roles).Where(x => x.Login == LoginTextBox.Text && x.Password == PasswordTextBox.Text).FirstOrDefault();

            if (user == null)
            {
                MessageBox.Show("Неправильно введён пароль или логин");
                return;
            }

            OpenedWindowForRoles(user);
        }

        public void OpenedWindowForRoles(User user)
        {
            switch (user.Roles.Id)
            {
                case 1:
                    WindowAdministrator windowAdministrator = new WindowAdministrator();
                    windowAdministrator.User = user;
                    windowAdministrator.Show();
                    this.Close();
                    break;

                case 2:
                    WindowMenager windowMenager = new WindowMenager();
                    windowMenager.User = user;
                    windowMenager.Show();
                    this.Close();
                    break;

                case 3:
                    WindowCatalog windowCatalog = new WindowCatalog();
                    windowCatalog.User = user;
                    windowCatalog.Show();
                    this.Close();
                    break;
            }
        }

        public bool ChekedInputs()
        {
            if(string.IsNullOrEmpty(LoginTextBox.Text) || string.IsNullOrEmpty(PasswordTextBox.Text))
            {   
                return false;
            }

            return true;
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            WindowCatalog windowCatalog = new WindowCatalog();
            windowCatalog.Show();
            this.Close();
        }
    }
}