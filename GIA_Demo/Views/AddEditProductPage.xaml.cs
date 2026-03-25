using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace GIA_BU_Demo.Views
{
    public partial class AddEditProductPage : Page
    {
        private DatabaseHelper db = new DatabaseHelper();
        private int? productId;
        private bool isEdit;

        public AddEditProductPage(int? id)
        {
            InitializeComponent();
            productId = id;
            isEdit = id.HasValue && id.Value > 0;

            LoadCategories();
            LoadManufacturers();

            if (isEdit) LoadProduct();
        }

        private void LoadCategories()
        {
            CategoryCombo.ItemsSource = db.GetCategories().DefaultView;
        }

        private void LoadManufacturers()
        {
            ManufacturerCombo.ItemsSource = db.GetManufacturers().DefaultView;
        }

        private void LoadProduct()
        {
            DataTable dt = db.GetProductById(productId.Value);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                NameBox.Text = row["Name"].ToString();
                PriceBox.Text = row["Price"].ToString();
                DiscountBox.Text = row["Discount"].ToString();
                QuantityBox.Text = row["Quantity"].ToString();
                DescriptionBox.Text = row["Description"].ToString();

                // Выбор категории
                int catId = Convert.ToInt32(row["CategoryId"]);
                foreach (DataRowView view in CategoryCombo.ItemsSource)
                {
                    if (Convert.ToInt32(view["Id"]) == catId)
                    {
                        CategoryCombo.SelectedItem = view;
                        break;
                    }
                }

                // Выбор производителя
                int manId = Convert.ToInt32(row["ManufacturerId"]);
                foreach (DataRowView view in ManufacturerCombo.ItemsSource)
                {
                    if (Convert.ToInt32(view["Id"]) == manId)
                    {
                        ManufacturerCombo.SelectedItem = view;
                        break;
                    }
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Валидация
                if (string.IsNullOrWhiteSpace(NameBox.Text))
                {
                    MessageBox.Show("Введите название товара", "Ошибка");
                    return;
                }

                if (!decimal.TryParse(PriceBox.Text, out decimal price) || price < 0)
                {
                    MessageBox.Show("Цена должна быть положительным числом", "Ошибка");
                    return;
                }

                if (!decimal.TryParse(DiscountBox.Text, out decimal discount) || discount < 0 || discount > 100)
                {
                    MessageBox.Show("Скидка должна быть от 0 до 100", "Ошибка");
                    return;
                }

                if (!int.TryParse(QuantityBox.Text, out int quantity) || quantity < 0)
                {
                    MessageBox.Show("Количество должно быть неотрицательным", "Ошибка");
                    return;
                }

                if (CategoryCombo.SelectedItem == null)
                {
                    MessageBox.Show("Выберите категорию", "Ошибка");
                    return;
                }

                if (ManufacturerCombo.SelectedItem == null)
                {
                    MessageBox.Show("Выберите производителя", "Ошибка");
                    return;
                }

                int categoryId = Convert.ToInt32(CategoryCombo.SelectedValue);
                int manufacturerId = Convert.ToInt32(ManufacturerCombo.SelectedValue);

                if (isEdit)
                {
                    db.UpdateProduct(productId.Value, NameBox.Text, categoryId, manufacturerId,
                                     DescriptionBox.Text, price, discount, quantity);
                    MessageBox.Show("Товар обновлен", "Успех");
                }
                else
                {
                    db.AddProduct(NameBox.Text, categoryId, manufacturerId, DescriptionBox.Text,
                                  price, discount, quantity);
                    MessageBox.Show("Товар добавлен", "Успех");
                }

                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}