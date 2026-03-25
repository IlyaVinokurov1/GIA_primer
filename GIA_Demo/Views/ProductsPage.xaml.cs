using GIA_BU_Demo.Models;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace GIA_BU_Demo.Views
{
    public partial class ProductsPage : Page
    {
        private DatabaseHelper db = new DatabaseHelper();
        private bool isAdmin => AppState.CurrentUser?.IsAdmin == true;
        private bool canFilter => AppState.CurrentUser?.IsManager == true || isAdmin;

        public ProductsPage()
        {
            InitializeComponent();
            DataContext = this;

            // Настройка видимости
            Resources.Add("BoolToVis", new BoolToVisibilityConverter());

            if (canFilter)
            {
                LoadCategories();
            }

            LoadProducts();
        }

        public string UserName => AppState.CurrentUser?.FullName ?? "Гость";
        public bool ShowFilters => canFilter;
        public bool IsAdmin => isAdmin;

        private void LoadCategories()
        {
            CategoryFilter.ItemsSource = db.GetCategories().DefaultView;
        }

        private void LoadProducts()
        {
            DataTable dt;

            if (canFilter)
            {
                string search = SearchBox?.Text ?? "";
                int? categoryId = CategoryFilter?.SelectedValue as int?;
                string sort = "";

                if (SortBox?.SelectedIndex == 0) sort = "ASC";
                else if (SortBox?.SelectedIndex == 1) sort = "DESC";

                dt = db.GetProductsFiltered(search, categoryId, sort);
            }
            else
            {
                dt = db.GetProducts();
            }

            // Добавляем вычисляемые поля
            dt.Columns.Add("FinalPrice", typeof(decimal));
            dt.Columns.Add("IsHighlight", typeof(bool));
            dt.Columns.Add("IsOutOfStock", typeof(bool));

            foreach (DataRow row in dt.Rows)
            {
                decimal price = Convert.ToDecimal(row["Price"]);
                decimal discount = Convert.ToDecimal(row["Discount"]);
                int quantity = Convert.ToInt32(row["Quantity"]);

                row["FinalPrice"] = price * (1 - discount / 100);
                row["IsHighlight"] = discount > 15;
                row["IsOutOfStock"] = quantity == 0;
            }

            ProductsGrid.ItemsSource = dt.DefaultView;
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => LoadProducts();
        private void CategoryFilter_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadProducts();
        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e) => LoadProducts();

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditProductPage(null));
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар", "Предупреждение");
                return;
            }

            DataRowView row = (DataRowView)ProductsGrid.SelectedItem;
            int id = Convert.ToInt32(row["Id"]);
            NavigationService.Navigate(new AddEditProductPage(id));
        }

        private void ProductsGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (isAdmin) EditButton_Click(null, null);
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар", "Предупреждение");
                return;
            }

            if (MessageBox.Show("Удалить товар?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                DataRowView row = (DataRowView)ProductsGrid.SelectedItem;
                int id = Convert.ToInt32(row["Id"]);
                db.DeleteProduct(id);
                LoadProducts();
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            AppState.Logout();
        }
    }

    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return (value is bool && (bool)value) ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            return value is Visibility && (Visibility)value == Visibility.Visible;
        }
    }
}