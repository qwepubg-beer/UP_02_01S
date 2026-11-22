using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.IO;
using Microsoft.Win32;
namespace UP_02_01.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddProductPage.xaml
    /// </summary>
    public partial class AddProductPage : Page
    {
        private Products _currentProduct;
        private string _oldImagePath = null;
        private string _tempNewImagePath = null;
        public AddProductPage(Products product = null)
        {
            InitializeComponent();
            _currentProduct = product;
            LoadComboBoxes();

            if (_currentProduct != null)
            {
                LoadProductData();
                BtnAdd.Visibility = Visibility.Collapsed;
                BtnSave.Visibility = Visibility.Visible;
                BtnDelete.Visibility = Visibility.Visible;
            }
            else
            {
                BtnAdd.Visibility = Visibility.Visible;
                BtnSave.Visibility = Visibility.Collapsed;
                BtnDelete.Visibility = Visibility.Collapsed;
            }
        }
        private void LoadComboBoxes()
        {
            CmbCategory.ItemsSource = Core.BicycleEntities.Product_Category.ToList();
            CmbManufactorer.ItemsSource = Core.BicycleEntities.Manufactorer.ToList();
            CmbSupplier.ItemsSource = Core.BicycleEntities.Suppliers.ToList();
            CmbUnit.ItemsSource = Core.BicycleEntities.Units.ToList();
        }
        private void LoadProductData()
        {
            TxtName.Text = _currentProduct.Name;
            TxtDescription.Text = _currentProduct.Description;
            CmbCategory.SelectedValue = _currentProduct.CategoryID;
            CmbManufactorer.SelectedValue = _currentProduct.ManufactorerID;
            CmbSupplier.SelectedValue = _currentProduct.SupplierID;
            TxtPrice.Text = _currentProduct.Price?.ToString();
            TxtQuantity.Text = _currentProduct.Quantity?.ToString();
            CmbUnit.SelectedValue = _currentProduct.UnitID;
            TxtDiscount.Text = _currentProduct.Discount?.ToString();
            ChkIsActive.IsChecked = _currentProduct.IsActive;
            _oldImagePath = _currentProduct.Photo;
            if (!string.IsNullOrEmpty(_oldImagePath) && File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _oldImagePath)))
            {
                ProductImage.Source = new BitmapImage(new Uri(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _oldImagePath), UriKind.Absolute));
            }
            else
            {
                ProductImage.Source = new BitmapImage(new Uri("pack://application:,,,/Images/picture.png"));
            }
        }
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Введите название товара.");
                return false;
            }

            if (!double.TryParse(TxtPrice.Text.Replace(".", ","), out double price) || price < 0)
            {
                MessageBox.Show("Цена должна быть неотрицательным числом (разрещены сотые).");
                return false;
            }

            if (!double.TryParse(TxtQuantity.Text.Replace(".", ","), out double quantity) || quantity < 0)
            {
                MessageBox.Show("Количество не может быть отрицательным.");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(TxtDiscount.Text) && (!double.TryParse(TxtDiscount.Text.Replace(".", ","), out double discount) || discount < 0 || discount > 100))
            {
                MessageBox.Show("Скидка должна быть от 0 до 100.");
                return false;
            }

            return true;
        }
        private void BtnChangeImage_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                    if (!Directory.Exists(imagesFolder))
                        Directory.CreateDirectory(imagesFolder);

                    string fileName = $"{Guid.NewGuid()}.png";
                    string newFilePath = Path.Combine(imagesFolder, fileName);
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(openFileDialog.FileName);
                    bitmap.DecodePixelWidth = 300;
                    bitmap.DecodePixelHeight = 200;
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    PngBitmapEncoder encoder = new PngBitmapEncoder();
                    encoder.Frames.Add(BitmapFrame.Create(bitmap));
                    using (FileStream stream = new FileStream(newFilePath, FileMode.Create))
                    {
                        encoder.Save(stream);
                    }
                    ProductImage.Source = new BitmapImage(new Uri(newFilePath, UriKind.Absolute));
                    _tempNewImagePath = Path.Combine("Images", fileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке изображения: {ex.Message}");
                }
            }
        }
        private void SaveProductToDb(bool isAdding)
        {
            if (!ValidateForm()) return;
            if (isAdding)
            {
                _currentProduct = new Products();
                Core.BicycleEntities.Products.Add(_currentProduct);
            }
            _currentProduct.Name = TxtName.Text;
            _currentProduct.Description = TxtDescription.Text;
            _currentProduct.CategoryID = CmbCategory.SelectedValue as int?;
            _currentProduct.ManufactorerID = CmbManufactorer.SelectedValue as int? ?? 0;
            _currentProduct.SupplierID = CmbSupplier.SelectedValue as int? ?? 0;
            _currentProduct.Price = double.Parse(TxtPrice.Text.Replace(".", ","));
            _currentProduct.Quantity = double.Parse(TxtQuantity.Text.Replace(".", ","));
            _currentProduct.UnitID = CmbUnit.SelectedValue as int? ?? 0;
            _currentProduct.Discount = string.IsNullOrWhiteSpace(TxtDiscount.Text) ? (double?)null : double.Parse(TxtDiscount.Text.Replace(".", ","));
            _currentProduct.IsActive = ChkIsActive.IsChecked ?? false;
            if (_tempNewImagePath != null)
            {
                if (!string.IsNullOrEmpty(_oldImagePath))
                {
                    string oldFullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _oldImagePath);
                    if (File.Exists(oldFullPath))
                    {
                        try { File.Delete(oldFullPath); } catch { /* Игнорируем ошибки блокировки */ }
                    }
                }
                _currentProduct.Photo = _tempNewImagePath;
            }
            try
            {
                Core.BicycleEntities.SaveChanges();
                MessageBox.Show("Данные успешно сохранены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            SaveProductToDb(true);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveProductToDb(false);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_currentProduct == null) return;
            if (MessageBox.Show("Вы уверены, что хотите удалить товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    if (!string.IsNullOrEmpty(_currentProduct.Photo))
                    {
                        string imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _currentProduct.Photo);
                        if (File.Exists(imgPath)) File.Delete(imgPath);
                    }
                    Core.BicycleEntities.Products.Remove(_currentProduct);
                    Core.BicycleEntities.SaveChanges();
                    MessageBox.Show("Товар удален.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            TxtName.Clear();
            TxtDescription.Clear();
            TxtPrice.Clear();
            TxtQuantity.Clear();
            TxtDiscount.Clear();
            ChkIsActive.IsChecked = false;
            CmbCategory.SelectedIndex = -1;
            CmbManufactorer.SelectedIndex = -1;
            CmbSupplier.SelectedIndex = -1;
            CmbUnit.SelectedIndex = -1;
            ProductImage.Source = new BitmapImage(new Uri("pack://application:,,,/Images/picture.png"));
            _tempNewImagePath = null;
        }
    }
    }
