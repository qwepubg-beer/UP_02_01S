using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using static UP_02_01.Services.Message;
namespace UP_02_01.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddProductPage.xaml
    /// </summary>
    public partial class AddProductPage : Page, ITrackChanges
    {
        private Product CurrentProduct;
        private string OldImagePath = null;
        private string TempNewImagePath = null;
        private bool isDirty = false;

        public AddProductPage(Product product = null)
        {
            InitializeComponent();
            CurrentProduct = product;
            DataContext = CurrentProduct;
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
            AttachChangeTracking(); 
            isDirty = false;
        }
        /// <summary>
        /// Реализация интерфейса 
        /// </summary>
        /// <returns>
        /// Булево значение,есть ли несохранененые изменения
        /// </returns>
        public bool HasUnsavedChanges() => isDirty;

        private void AttachChangeTracking()
        {
            TxtName.TextChanged += OnFieldChanged;
            TxtDescription.TextChanged += OnFieldChanged;
            TxtPrice.TextChanged += OnFieldChanged;
            TxtQuantity.TextChanged += OnFieldChanged;
            TxtDiscount.TextChanged += OnFieldChanged;
            TxtUnit.TextChanged += OnFieldChanged;

            CmbCategory.SelectionChanged += OnFieldChanged;
            CmbManufactorer.SelectionChanged += OnFieldChanged;
            CmbSupplier.SelectionChanged += OnFieldChanged;
        }

        private void OnFieldChanged(object sender, EventArgs e) => isDirty = true;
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
            TxtQuantity.Text = CurrentProduct.Amount.ToString();
            OldImagePath = CurrentProduct.ImageUrl;
        }
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                ShowError("Введите название товара.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(TxtUnit.Text))
            {
                ShowError("Введите единицу измерения.");
                return false;
            }

            if (!double.TryParse(TxtPrice.Text.Replace(".", ","), out double price) || price < 0)
            {
                ShowError("Цена должна быть неотрицательным числом (разрешены сотые).");
                return false;
            }

            if (!int.TryParse(TxtQuantity.Text, out int quantity) || quantity < 0)
            {
                ShowError("Количество должно быть целым неотрицательным числом.");
                return false;
            }

            if (!string.IsNullOrWhiteSpace(TxtDiscount.Text) &&
                (!int.TryParse(TxtDiscount.Text, out int discount) || discount < 0 || discount > 100))
            {
                ShowError("Скидка должна быть от 0 до 100.");
                return false;
            }

            return true;
        }
        private void BtnChangeImage_Click(object sender, RoutedEventArgs e)
        {
            var ofd = new OpenFileDialog
            {
                Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg"
            };

            if (ofd.ShowDialog() == true)
            {
                TempNewImagePath = ofd.FileName;
                ProductImage.Source = new BitmapImage(new Uri(ofd.FileName, UriKind.Absolute));
                isDirty = true;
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
            CurrentProduct.CategoryID = CmbCategory.SelectedValue as int? ?? 1;
            CurrentProduct.ManufacturerID = CmbManufactorer.SelectedValue as int? ?? 1;
            CurrentProduct.Supplier = CmbSupplier.SelectedValue as int? ?? 1;
            CurrentProduct.Price = double.Parse(TxtPrice.Text.Replace(".", ","));
            CurrentProduct.Amount = int.Parse(TxtQuantity.Text);
            CurrentProduct.Unit = TxtUnit.Text;
            CurrentProduct.Discount = string.IsNullOrWhiteSpace(TxtDiscount.Text)? 0: int.Parse(TxtDiscount.Text);
            CurrentProduct.ImageP = TempNewImagePath;
            CurrentProduct.Article = "";
            CurrentProduct.IsActive= true;
            TempNewImagePath = null;
            try
            {
                Core.ToyEntities.SaveChanges();
                isDirty = false;
                ShowInfo(isAdding ? "Товар добавлен!" : "Данные успешно сохранены!");
            }
            catch (DbEntityValidationException ex)
            {
                StringBuilder sb = new StringBuilder();
                foreach (var failure in ex.EntityValidationErrors)
                {
                    sb.AppendLine($"Сущность: {failure.Entry.Entity.GetType().Name}");
                    foreach (var error in failure.ValidationErrors)
                    {
                        sb.AppendLine($" - Поле: {error.PropertyName}, Ошибка: {error.ErrorMessage}");
                    }
                }
                ShowError(sb.ToString());            
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e) => SaveProductToDb(true);
        private void BtnSave_Click(object sender, RoutedEventArgs e) => SaveProductToDb(false);

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentProduct == null) return;

            if (MessageBox.Show("Вы уверены, что хотите удалить товар?",
                                "Подтверждение",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    if (!string.IsNullOrEmpty(CurrentProduct.ImageUrl) && CurrentProduct.ImageUrl != "picture.png")
                    {
                        string imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", CurrentProduct.ImageUrl);
                        if (File.Exists(imgPath)) File.Delete(imgPath);
                    }
                    CurrentProduct.IsActive = false; 
                    Core.ToyEntities.SaveChanges();

                    isDirty = false;
                    ShowInfo("Товар удалён.");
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
            TxtUnit.Clear();
            CmbCategory.SelectedIndex = -1;
            CmbManufactorer.SelectedIndex = -1;
            CmbSupplier.SelectedIndex = -1;
            ProductImage.Source = new BitmapImage(new Uri("pack://application:,,,/Images/picture.png"));
            TempNewImagePath = null;
            isDirty = true; 
        }
    }
}
