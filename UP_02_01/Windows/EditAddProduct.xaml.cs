using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace UP_02_01.Windows
{
    /// <summary>
    /// Логика взаимодействия для EditAddProduct.xaml
    /// </summary>
    public partial class EditAddProduct : Window
    {
        private Products _currentProduct;
        private bool _isEditMode = false;
        private string _oldImagePath = null;
        private string _tempNewImagePath = null;
        private static bool _isWindowOpen = false;
        public EditAddProduct(Products product = null)
        {
            InitializeComponent();
            _currentProduct = product;
            // Защита от открытия нескольких окон
            if (_isWindowOpen)
            {
                MessageBox.Show("Окно редактирования уже открыто!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                this.Close();
                return;
            }
            _isWindowOpen = true;
            this.Closed += (s, e) => { _isWindowOpen = false; };
            LoadComboBoxes();

            if (_currentProduct != null)
            {
                _isEditMode = true;
                LoadProductData();
                BtnAdd.Visibility = Visibility.Collapsed;
                BtnSave.Visibility = Visibility.Visible;
                BtnDelete.Visibility = Visibility.Visible;
            }
            else
            {
                _isEditMode = false;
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
        private string GetNextProductId()
        {
            // Предполагаем, что ID - это строка, представляющая число.
            var maxId = Core.BicycleEntities.Products.AsEnumerable()
                .Select(p => int.TryParse(p.ProductID, out int id) ? id : 0)
                .DefaultIfEmpty(0)
                .Max();
            return (maxId + 1).ToString();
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
                    // 1. Проверяем размеры изображения
                    BitmapDecoder decoder = BitmapDecoder.Create(
                        new Uri(openFileDialog.FileName),
                        BitmapCreateOptions.DelayCreation,
                        BitmapCacheOption.None);

                    if (decoder.Frames[0].PixelWidth > 300 || decoder.Frames[0].PixelHeight > 200)
                    {
                        MessageBox.Show("Размер изображения не должен превышать 300x200 пикселей. Пожалуйста, выберите другое фото.",
                                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    // 2. Создаем папку Images, если её нет
                    string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                    if (!Directory.Exists(imagesFolder))
                        Directory.CreateDirectory(imagesFolder);

                    // 3. Генерируем уникальное имя файла (сохраняем оригинальное расширение)
                    string extension = Path.GetExtension(openFileDialog.FileName);
                    string fileName = $"{Guid.NewGuid()}{extension}";
                    string newFilePath = Path.Combine(imagesFolder, fileName);

                    // 4. Просто копируем файл
                    File.Copy(openFileDialog.FileName, newFilePath, true);

                    // 5. Отображаем новое фото
                    ProductImage.Source = new BitmapImage(new Uri(newFilePath, UriKind.Absolute));

                    // Запоминаем временный путь для сохранения в БД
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

            // Если добавляем - создаем новый объект
            if (isAdding)
            {
                _currentProduct = new Products();
                Core.BicycleEntities.Products.Add(_currentProduct);
            }

            // Заполняем / Обновляем поля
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

            // Логика работы с изображением
            if (_tempNewImagePath != null)
            {
                // Если было старое фото - удаляем его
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
                this.DialogResult = true;
                this.Close();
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

            // Проверка: есть ли товар в заказах
            bool isInOrders = Core.BicycleEntities.Order_items.Any(oi => oi.ProductID == _currentProduct.ProductID);
            if (isInOrders)
            {
                MessageBox.Show("Невозможно удалить товар, так как он присутствует в заказах.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    // Удаление изображения
                    if (!string.IsNullOrEmpty(_currentProduct.Photo))
                    {
                        string imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _currentProduct.Photo);
                        if (File.Exists(imgPath)) File.Delete(imgPath);
                    }

                    Core.BicycleEntities.Products.Remove(_currentProduct);
                    Core.BicycleEntities.SaveChanges();
                    MessageBox.Show("Товар удален.");
                    this.DialogResult = true;
                    this.Close();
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

