using BookShop.Models;
using Microsoft.EntityFrameworkCore;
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
using System.Windows.Shapes;
using System.IO;

namespace BookShop
{
    /// <summary>
    /// Логика взаимодействия для WindowCatalog.xaml
    /// </summary>
    public partial class WindowCatalog : Window
    {
        public WindowCatalog()
        {
            InitializeComponent();
        }

        private User _user;
        private BookShopContext _dataBase = new BookShopContext();
        public User User { get { return _user; } set { _user = value; } }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            GetCatalog();
            if(User != null)
            FIOUserLabel.Content = $"{User.Lastname} {User.Name} {User.Surname}";
        }

        public void GetCatalog()
        {
            TovarsListView.ItemsSource = _dataBase.Tovars
                 .Include(x => x.IdCategoryNavigation)
                .Include(x => x.IdManufacturerNavigation)
                .Include(x => x.IdUnitNavigation)
                .Include(x => x.OrderSuppliers)
                .ThenInclude(os => os.IdSupplierNavigation).ToList();

            //подгрузка фото к каждому товару
            GetImage();
            GetRedBacgroundItems();
            TovarsListView.Items.Refresh();
        }

        public void GetImage()
        {
            foreach (Tovar stroka in TovarsListView.Items)
            {
                if (string.IsNullOrEmpty(stroka.Image))
                {
                    stroka.Image = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image", "picture.png");
                }
                else
                {
                    string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image", stroka.Image);
                    stroka.Image = System.IO.File.Exists(fullPath)
                        ? fullPath
                        : System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image", "picture.png");
                }
            }
        }

        public void GetRedBacgroundItems()
        {
            foreach (Tovar stroka in TovarsListView.Items)
            {
                if (stroka.Sales > 25)
                    stroka.Backcround = "#23E1EF";
                if (stroka.CountInCtock == 0)
                    stroka.Backcround = "gray";

            }
            TovarsListView.Items.Refresh();
        }


        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow windowAutification = new MainWindow();
            windowAutification.Show();
            this.Close();
        }
    }
}
