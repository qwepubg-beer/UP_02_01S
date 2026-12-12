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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;
using static UP_02_01.Services.Message;
namespace UP_02_01.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddOrderPage.xaml
    /// </summary>
    public partial class AddOrderPage : Page, ITrackChanges
    {
        private Order CurrentOrder;
        private bool isDirty = false;

        public AddOrderPage(Order order = null)
        {
            InitializeComponent();
            CurrentOrder = order;

            LoadComboBoxes();

            if (CurrentOrder != null)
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
            Article.TextChanged += OnFieldChanged;
            CmbStatatus.SelectionChanged += OnFieldChanged;
            CmbDeviveryPoint.SelectionChanged += OnFieldChanged;
            OrderDatePicker.SelectedDateChanged += OnFieldChanged;
            DiliveryDatePicker.SelectedDateChanged += OnFieldChanged;
        }
        private void OnFieldChanged(object sender, EventArgs e) => isDirty = true;
        private void LoadComboBoxes()
        {
            CmbStatatus.ItemsSource = Core.ToyEntities.Status.ToList();
            CmbDeviveryPoint.ItemsSource = Core.ToyEntities.PickUpPoint.ToList();
        }
        private void LoadProductData()
        {
            Article.Text = CurrentOrder.Article;
            CmbStatatus.SelectedValue = CurrentOrder.StatusID;
            CmbDeviveryPoint.SelectedValue = CurrentOrder.IDPickUpPoint;
            OrderDatePicker.SelectedDate = CurrentOrder.OrderDate;
            DiliveryDatePicker.SelectedDate = CurrentOrder.DeliveryDate;
        }
        private void SaveProductToDb(bool isAdding)
        {
            if (isAdding)
            {
                CurrentOrder = new Order();
                Core.ToyEntities.Order.Add(CurrentOrder);
                BtnClear.Visibility = Visibility.Visible;
            }

            CurrentOrder.Article = Article.Text;
            CurrentOrder.OrderDate = OrderDatePicker.SelectedDate;
            CurrentOrder.DeliveryDate = DiliveryDatePicker.SelectedDate;
            CurrentOrder.StatusID = CmbStatatus.SelectedValue as int? ?? 0;
            CurrentOrder.IDPickUpPoint = CmbDeviveryPoint.SelectedValue as int? ?? 0;

            try
            {
                Core.ToyEntities.SaveChanges();
                isDirty = false; 
                ShowInfo(isAdding ? "Заказ добавлен!" : "Заказ изменён!");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }
        private void BtnAdd_Click(object sender, RoutedEventArgs e) => SaveProductToDb(true);
        private void BtnSave_Click(object sender, RoutedEventArgs e) => SaveProductToDb(false);

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentOrder == null) return;

            if (MessageBox.Show("Вы уверены, что хотите удалить заказ?",
                                "Подтверждение",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var orderProducts = Core.ToyEntities.OrderProduct.Where(op => op.OrderID == CurrentOrder.ID).ToList();
                    foreach (var product in orderProducts)
                        Core.ToyEntities.OrderProduct.Remove(product);
                    Core.ToyEntities.Order.Remove(CurrentOrder);
                    Core.ToyEntities.SaveChanges();
                    isDirty = false;
                    ShowInfo("Заказ и его состав удалены.");
                }
                catch (Exception ex)
                {
                    ShowError($"Ошибка удаления: {ex.Message}");
                }
            }
        }
        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            Article.Clear();
            CmbStatatus.SelectedIndex = -1;
            CmbDeviveryPoint.SelectedIndex = -1;
            OrderDatePicker.SelectedDate = DateTime.Now;
            DiliveryDatePicker.SelectedDate = DateTime.Now;
            isDirty = true;
        }
    }
}
