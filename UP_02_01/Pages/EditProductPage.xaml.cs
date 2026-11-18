using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace UP_02_01.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditProductPage.xaml
    /// </summary>
    public partial class EditProductPage : Page
    {
        private Products _selectedProduct = null;
        private bool _isDirty = false;
        public EditProductPage()
        {
            InitializeComponent();
            LoadData();
        }
        private void LoadData()
        {
            ProductsListView.ItemsSource = Core.BicycleEntities.Products.ToList();
            var categories = Core.BicycleEntities.Product_Category.ToList();
            var manufacturers = Core.BicycleEntities.Manufactorer.ToList();
            var suppliers = Core.BicycleEntities.Suppliers.ToList();
            CmbCategory.ItemsSource = categories;
            CmbManufactorer.ItemsSource = manufacturers;
            CmbSupplier.ItemsSource = suppliers;
        }
        private void ProductsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductsListView.SelectedItem is Products product)
            {
                _selectedProduct = product;
                TxtName.Text = product.Name;
                TxtDescription.Text = product.Description;
                CmbCategory.SelectedValue = product.CategoryID;
                CmbManufactorer.SelectedValue = product.ManufactorerID;
                CmbSupplier.SelectedValue = product.SupplierID;
                TxtPrice.Text = product.Price?.ToString();
                TxtQuantity.Text = product.Quantity?.ToString();
                TxtDiscount.Text = product.Discount?.ToString();
                TxtPhoto.Text = product.Photo;
                ChkIsActive.IsChecked = product.IsActive;
            }
        }
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            _selectedProduct = null;
            ClearForm();
            TxtName.Focus();
        }
        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(TxtName.Text))
                {
                    MessageBox.Show("Введите название товара!");
                    return;
                }

                if (_selectedProduct == null)
                {
                    var newProduct = new Products
                    {
                        ProductID = Guid.NewGuid().ToString().Substring(0, 8),
                        Name = TxtName.Text,
                        Description = TxtDescription.Text,
                        CategoryID = (int?)CmbCategory.SelectedValue,
                        ManufactorerID = (int)CmbManufactorer.SelectedValue,
                        SupplierID = (int)CmbSupplier.SelectedValue,
                        Price = string.IsNullOrEmpty(TxtPrice.Text) ? (double?)null : double.Parse(TxtPrice.Text),
                        Quantity = string.IsNullOrEmpty(TxtQuantity.Text) ? (int?)null : int.Parse(TxtQuantity.Text),
                        Discount = string.IsNullOrEmpty(TxtDiscount.Text) ? (double?)null : double.Parse(TxtDiscount.Text),
                        Photo = TxtPhoto.Text,
                        IsActive = ChkIsActive.IsChecked ?? false
                    };
                    Core.BicycleEntities.Products.Add(newProduct);
                }
                else
                {
                    var prodToUpdate = Core.BicycleEntities.Products.Find(_selectedProduct.ProductID);
                    if (prodToUpdate != null)
                    {
                        prodToUpdate.Name = TxtName.Text;
                        prodToUpdate.Description = TxtDescription.Text;
                        prodToUpdate.CategoryID = (int?)CmbCategory.SelectedValue;
                        prodToUpdate.ManufactorerID = (int)CmbManufactorer.SelectedValue;
                        prodToUpdate.SupplierID = (int)CmbSupplier.SelectedValue;
                        prodToUpdate.Price = string.IsNullOrEmpty(TxtPrice.Text) ? (double?)null : double.Parse(TxtPrice.Text);
                        prodToUpdate.Quantity = string.IsNullOrEmpty(TxtQuantity.Text) ? (int?)null : int.Parse(TxtQuantity.Text);
                        prodToUpdate.Discount = string.IsNullOrEmpty(TxtDiscount.Text) ? (double?)null : double.Parse(TxtDiscount.Text);
                        prodToUpdate.Photo = TxtPhoto.Text;
                        prodToUpdate.IsActive = ChkIsActive.IsChecked ?? false;
                    }
                }

                Core.BicycleEntities.SaveChanges();
                LoadData();
                ClearForm();
                MessageBox.Show("Данные сохранены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedProduct != null)
            {
                if (MessageBox.Show("Удалить выбранный товар?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    try
                    {
                        var prod = Core.BicycleEntities.Products.Find(_selectedProduct.ProductID);
                        if (prod != null)
                        {
                            prod.IsActive = false;
                            Core.BicycleEntities.SaveChanges();
                            LoadData();
                            ClearForm();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления (возможно, товар есть в заказах): " + ex.Message);
                    }
                }
            }
        }
        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            TxtName.Text = "";
            TxtDescription.Text = "";
            TxtPrice.Text = "";
            TxtQuantity.Text = "";
            TxtDiscount.Text = "";
            TxtPhoto.Text = "";
            CmbCategory.SelectedIndex = -1;
            CmbManufactorer.SelectedIndex = -1;
            CmbSupplier.SelectedIndex = -1;
            ChkIsActive.IsChecked = false;
            ProductsListView.SelectedItem = null;
            _selectedProduct = null;
        }
    }
}

