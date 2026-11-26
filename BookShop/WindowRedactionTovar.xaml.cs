using BookShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BookShop
{
    /// <summary>
    /// Логика взаимодействия для WindowRedactionTovar.xaml
    /// </summary>
    public partial class WindowRedactionTovar : Window
    {
        public WindowRedactionTovar()
        {
            InitializeComponent();
        }
        Tovar _tovar;
        public Tovar Tovar {get { return _tovar;} set { _tovar = value; } }
        BookShopContext _dataBase = new BookShopContext();

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            GetDataComboBox();
            GetDataTovar();
        }

        public void GetDataComboBox()
        {
            UnitComboBox.ItemsSource = _dataBase.Units.ToList();
            CategoryComboBox.ItemsSource = _dataBase.Categorys.ToList();
        }

        public void GetDataTovar()
        {
            NameTextBox.Text = Tovar.Name;
            ArtikulTextBox.Text = Tovar.Article;
            PriceTextBox.Text = "" + Tovar.Price;
            SalesTextBox.Text = "" + Tovar.Sales;
            UnitComboBox.SelectedIndex = (int)Tovar.IdUnit - 1;
            CountInStockTextBox.Text = "" + Tovar.CountInCtock;
            ManafacturerTextBox.Text = Tovar.IdManufacturerNavigation.Name;
            CategoryComboBox.SelectedIndex = (int)Tovar.IdCategory;
            OpisanieTextBox.Text = Tovar.Opisanie;
            SupplerListBox.ItemsSource = _dataBase.OrderSuppliers.ToList();
            GetImage();
        }

        public void GetImage()
        {
            string fullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image", Tovar.Image ?? "");
            string path = System.IO.File.Exists(fullPath)
                ? fullPath
                : System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image", "picture.png");

            System.Windows.Media.Imaging.BitmapImage bitmap = new System.Windows.Media.Imaging.BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(path, UriKind.Absolute);
            bitmap.CacheOption = System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
            bitmap.EndInit();

            TovarImage.Source = bitmap;
        }

        private void ChangeImageButton_Click(object sender, RoutedEventArgs e)
        {
            //доделать
        }
    }
}
