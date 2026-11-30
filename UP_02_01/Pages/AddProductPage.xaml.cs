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
using static UP_02_01.Services.Message;
namespace UP_02_01.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddProductPage.xaml
    /// </summary>
    public partial class AddProductPage : Page
    {
        private Product CurrentProduct;
        private string OldImagePath = null;
        private string TempNewImagePath = null;
        private bool isDirty = false;
        public AddProductPage(Product product = null)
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
            CmbCategory.ItemsSource = Core.ToyEntities.Category.ToList();
            CmbManufactorer.ItemsSource = Core.ToyEntities.Manufacturer.ToList();
            CmbSupplier.ItemsSource = Core.ToyEntities.Supplier.ToList();
        }
        private void LoadProductData()
        {
            TxtId.Text = CurrentProduct.ID.ToString();
            TxtName.Text = CurrentProduct.Name;
            TxtDescription.Text = CurrentProduct.Description;
            CmbCategory.SelectedValue = CurrentProduct.CategoryID;
            CmbManufactorer.SelectedValue = CurrentProduct.ManufacturerID;
            CmbSupplier.SelectedValue = CurrentProduct.Supplier;
            TxtPrice.Text = CurrentProduct.Price.ToString();
            TxtUnit.Text = CurrentProduct.Unit;
            TxtDiscount.Text = CurrentProduct.Discount.ToString();
            ChkIsActive.IsChecked = CurrentProduct.idDeleted;
            TxtQuantity.Text=CurrentProduct.Amount.ToString();  
            OldImagePath = CurrentProduct.ImageP;
        }
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                ShowError("Введите название товара.");
                return false;
            }

            if (!double.TryParse(TxtPrice.Text.Replace(".", ","), out double price) || price < 0)
            {
                ShowError("Цена должна быть неотрицательным числом (разрещены сотые).");
                return false;
            }

            if (!double.TryParse(TxtQuantity.Text.Replace(".", ","), out double quantity) || quantity < 0)
            {
                ShowError("Количество не может быть отрицательным.");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(TxtDiscount.Text) && (!double.TryParse(TxtDiscount.Text.Replace(".", ","), out double discount) || discount < 0 || discount > 100))
            {
                ShowError("Скидка должна быть от 0 до 100.");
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
                CurrentProduct.ImageP = openFileDialog.FileName;
                ProductImage.Source = new BitmapImage(new Uri(CurrentProduct.ImageP, UriKind.Absolute));
            }
        } 
        private void SaveProductToDb(bool isAdding)
        {
            if (!ValidateForm()) return;
            if (isAdding)
            {
                CurrentProduct = new Product();
                Core.ToyEntities.Product.Add(CurrentProduct);
            }
            CurrentProduct.Name = TxtName.Text;
            CurrentProduct.Description = TxtDescription.Text;
            CurrentProduct.CategoryID = CmbCategory.SelectedValue as int? ?? 0;
            CurrentProduct.ManufacturerID = CmbManufactorer.SelectedValue as int? ?? 0;
            CurrentProduct.Supplier = CmbSupplier.SelectedValue as int? ?? 0;
            CurrentProduct.Price = double.Parse(TxtPrice.Text.Replace(".", ","));
            CurrentProduct.Amount = int.Parse(TxtQuantity.Text.Replace(".", ","));
            CurrentProduct.Unit = TxtUnit.Text;
            CurrentProduct.Discount = int.Parse(TxtDiscount.Text.Replace(".", ","));
            CurrentProduct.idDeleted = ChkIsActive.IsChecked ?? false;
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
                        catch (Exception ex)
                        {
                            ShowError($"Ошибка сохранения: {ex.Message}");
                        }
                    }
                }
                CurrentProduct.ImageUrl = TempNewImagePath;
            }

            try
            {
                Core.ToyEntities.SaveChanges();
                ShowInfo("Данные успешно сохранены!");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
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
                    if (!string.IsNullOrEmpty(CurrentProduct.ImageUrl))
                    {
                        string imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, CurrentProduct.ImageUrl);
                        if (File.Exists(imgPath)) File.Delete(imgPath);
                    }
                    Core.ToyEntities.Product.Remove(CurrentProduct);
                    Core.ToyEntities.SaveChanges();
                    ShowInfo("Товар удален.");
                }
                catch (Exception ex)
                {
                    ShowError($"Ошибка удаления: {ex.Message}");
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
            TxtUnit.Clear();
            ProductImage.Source = new BitmapImage(new Uri("pack://application:,,,/Images/picture.png"));
            TempNewImagePath = null;
        }
    }
    }
