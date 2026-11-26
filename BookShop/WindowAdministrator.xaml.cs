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

namespace BookShop
{
    /// <summary>
    /// Логика взаимодействия для WindowAdministrator.xaml
    /// </summary>
    public partial class WindowAdministrator : Window
    {
        public WindowAdministrator()
        {
            InitializeComponent();
        }


        private User _user;
        private BookShopContext _dataBase = new BookShopContext();
        public User User { get { return _user; } set { _user = value; } }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (User != null)
                FIOUserLabel.Content = $"{User.Lastname} {User.Name} {User.Surname}";
            GetCatalog();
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
            //Изменение фона бэграунда
            GetRedBacgroundItems();
            TovarsListView.Items.Refresh();
        }

        //переопределил метод что бы не прописывать обновления это го же списка
        public void GetCatalog(List<Tovar> tovar)
        {
            if (string.IsNullOrEmpty(TextBoxSearch.Text))
            {
                TovarsListView.ItemsSource = tovar;
            }
            else
            {
                TovarsListView.ItemsSource = tovar.Where(x => x.Name.Contains(TextBoxSearch.Text));
            }

            //подгрузка фото к каждому товару
            GetImage();
            GetRedBacgroundItems();
            TovarsListView.Items.Refresh();
            SortCatalog();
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

        public void SortCatalog()
        {
            int variantIndex = VariantSortComboBox.SelectedIndex; //  Цена, Количество на складе
            int typeIndex = TypeSortComboBox.SelectedIndex;       // По возрастанию, По убыванию
            var LastVersionListView = TovarsListView.Items.Cast<Tovar>();

            // Сортируем только если в ОБЕИХ списках выбрано что-то кроме "Нету" (> 0)
            if (variantIndex > 0 && typeIndex > 0)
            {
                bool isAscending = (typeIndex == 1); // true = по возрастанию, false = по убыванию

                switch (variantIndex)
                {
                    // Цена
                    case 1:
                        TovarsListView.ItemsSource = isAscending
                            ? LastVersionListView.OrderBy(p => p.Price)
                            : LastVersionListView.OrderByDescending(p => p.Price);
                        break;
                    // Количество на складе
                    case 2:
                        TovarsListView.ItemsSource = isAscending
                            ? LastVersionListView.OrderBy(p => p.CountInCtock)
                            : LastVersionListView.OrderByDescending(p => p.CountInCtock);
                        break;
                }
            }
            else
            {
                
                TovarsListView.ItemsSource = LastVersionListView.OrderBy(p => p.Id);
            }
        }

        private void VariantSortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SortCatalog();
        }

        //сортивка больше меньше
        private void TypeSortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SortCatalog();
        }

        public List<Tovar> GetListFilteTovars(int index)
        {
            var Newlist = new List<Tovar>();
            switch (index)
            {
                case 1:
                    Newlist = _dataBase.Tovars.Include(x => x.IdCategoryNavigation)
                    .Include(x => x.IdManufacturerNavigation)
                    .Include(x => x.IdUnitNavigation)
                    .Include(x => x.OrderSuppliers)
                    .ThenInclude(os => os.IdSupplierNavigation).Where(p => p.Sales >= 0 && p.Sales < 13).ToList();
                    break;
                case 2:
                    Newlist = _dataBase.Tovars.Include(x => x.IdCategoryNavigation)
                    .Include(x => x.IdManufacturerNavigation)
                    .Include(x => x.IdUnitNavigation)
                    .Include(x => x.OrderSuppliers)
                    .ThenInclude(os => os.IdSupplierNavigation).Where(p => p.Sales >= 13 && p.Sales < 17).ToList();
                    break;
                case 3:
                    Newlist = _dataBase.Tovars.Include(x => x.IdCategoryNavigation)
                    .Include(x => x.IdManufacturerNavigation)
                    .Include(x => x.IdUnitNavigation)
                    .Include(x => x.OrderSuppliers)
                    .ThenInclude(os => os.IdSupplierNavigation).Where(p => p.Sales >= 17).ToList();
                    break;
            }
            return Newlist;
        }

        private void TextBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string searchText = TextBoxSearch.Text;
            int itemTypeFilter = ComboBoxTypeFilter.SelectedIndex;
            int itemVariantFilter = VariantSortComboBox.SelectedIndex;
            if (itemTypeFilter > 0 && itemVariantFilter > 0)
            {
                List<Tovar> SpisokTovars = GetListFilteTovars(ComboBoxTypeFilter.SelectedIndex);
                GetCatalog(SpisokTovars.Where(x => x.Name.Contains(searchText)).ToList());
            }
            else
            {
                if (!string.IsNullOrEmpty(searchText))
                {
                    GetCatalog(_dataBase.Tovars
                    .Include(x => x.IdCategoryNavigation)
                    .Include(x => x.IdManufacturerNavigation)
                    .Include(x => x.IdUnitNavigation)
                    .Include(x => x.OrderSuppliers)
                    .ThenInclude(os => os.IdSupplierNavigation).Where(x => x.Name.Contains(searchText)).ToList());
                }
                else
                {
                    GetCatalog();
                }
            }
        }

        private void ComboBoxTypeFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            GetCatalog(GetListFilteTovars(ComboBoxTypeFilter.SelectedIndex).ToList());
        }

        private void TovarsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            WindowRedactionTovar windowRedactionTovar = new WindowRedactionTovar();
            windowRedactionTovar.Tovar = (Tovar)TovarsListView.SelectedItem;
            windowRedactionTovar.Show();
        }
    }
}
