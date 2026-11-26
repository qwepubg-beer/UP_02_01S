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
        private Products CurrentProduct;
        private string OldImagePath = null;
        private string TempNewImagePath = null;
        private bool isDirty = false;
        public AddProductPage(Products product = null)
        {
            InitializeComponent();
            CurrentProduct = product;
            LoadComboBoxes();

            if (CurrentProduct != null)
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
        public bool HasUnsavedChanges()
        {
            return isDirty;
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
            TxtId.Text = CurrentProduct.Id.ToString();
            TxtName.Text = CurrentProduct.Name;
            TxtDescription.Text = CurrentProduct.Description;
            CmbCategory.SelectedValue = CurrentProduct.CategoryID;
            CmbManufactorer.SelectedValue = CurrentProduct.ManufactorerID;
            CmbSupplier.SelectedValue = CurrentProduct.SupplierID;
            TxtPrice.Text = CurrentProduct.Price?.ToString();
            TxtQuantity.Text = CurrentProduct.Quantity?.ToString();
            CmbUnit.SelectedValue = CurrentProduct.UnitID;
            TxtDiscount.Text = CurrentProduct.Discount?.ToString();
            ChkIsActive.IsChecked = CurrentProduct.IsActive;
            OldImagePath = CurrentProduct.Photo;
            if (!string.IsNullOrEmpty(OldImagePath) && File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, OldImagePath)))
            {
                ProductImage.Source = new BitmapImage(new Uri(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, OldImagePath), UriKind.Absolute));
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
        /// <summary>
        /// Изменение изображения. Открытие проводника, выбор файла изображения, сохранение в папку Images в корне проекта.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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
                    TempNewImagePath = fileName;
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
                CurrentProduct = new Products();
                Core.BicycleEntities.Products.Add(CurrentProduct);
            }
            CurrentProduct.Name = TxtName.Text;
            CurrentProduct.Description = TxtDescription.Text;
            CurrentProduct.CategoryID = CmbCategory.SelectedValue as int?;
            CurrentProduct.ManufactorerID = CmbManufactorer.SelectedValue as int? ?? 0;
            CurrentProduct.SupplierID = CmbSupplier.SelectedValue as int? ?? 0;
            CurrentProduct.Price = double.Parse(TxtPrice.Text.Replace(".", ","));
            CurrentProduct.Quantity = double.Parse(TxtQuantity.Text.Replace(".", ","));
            CurrentProduct.UnitID = CmbUnit.SelectedValue as int? ?? 0;
            CurrentProduct.Discount = string.IsNullOrWhiteSpace(TxtDiscount.Text) ? (double?)null : double.Parse(TxtDiscount.Text.Replace(".", ","));
            CurrentProduct.IsActive = ChkIsActive.IsChecked ?? false;
            if (TempNewImagePath != null)
            {
                if (!string.IsNullOrEmpty(OldImagePath) && OldImagePath != "picture.png")
                {
                    string oldFullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", OldImagePath);
                    if (File.Exists(oldFullPath))
                    {
                        try
                        {
                            File.Delete(oldFullPath);
                        }
                        catch (IOException)
                        {
                        }
                    }
                }
                CurrentProduct.Photo = TempNewImagePath;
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
            isDirty = true;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveProductToDb(false);
            isDirty = true;
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentProduct == null) return;
            if (MessageBox.Show("Вы уверены, что хотите удалить товар?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    if (!string.IsNullOrEmpty(CurrentProduct.Photo))
                    {
                        string imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CurrentProduct.Photo);
                        if (File.Exists(imgPath)) File.Delete(imgPath);
                    }
                    Core.BicycleEntities.Products.Remove(CurrentProduct);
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
            TempNewImagePath = null;
        }
    }
    }
