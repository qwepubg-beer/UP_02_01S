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
    public partial class AddOrderPage : Page
    {
        private Order CurrentOrder;
        public AddOrderPage(Order order = null)
        {
            InitializeComponent();
            CurrentOrder = order;
            if (CurrentOrder != null)
            {
                LoadProductData();
                LoadComboBoxes();
                BtnAdd.Visibility = Visibility.Collapsed;
                BtnSave.Visibility = Visibility.Visible;
                BtnDelete.Visibility = Visibility.Visible;
            }
            else
            {
                LoadComboBoxes();
                BtnAdd.Visibility = Visibility.Visible;
                BtnSave.Visibility = Visibility.Collapsed;
                BtnDelete.Visibility = Visibility.Collapsed;
            }
        }
        private void LoadComboBoxes()
        {
            CmbStatatus.ItemsSource = Core.BicycleEntities.Status.ToList();
            CmbDeviveryPoint.ItemsSource = Core.BicycleEntities.PickUpPoint.ToList();
        }
        private void LoadProductData()
        {
            Article.Text = CurrentOrder.Article;
            CmbStatatus.SelectedValue = CurrentOrder.StatusId;
            CmbDeviveryPoint.SelectedValue = CurrentOrder.PickUpPoint;
            OrderDatePicker.SelectedDate = CurrentOrder.OrderDate;
            DiliveryDatePicker.SelectedDate = CurrentOrder.ReceivingDate;
        }
        private bool ValidateForm()
        {
            if (Article.Text.Length<50)
            {
                ShowInfo("Артикль должен быть меньше 50 символов.");
                return false;
            }
            return true;
        }
        private void SaveProductToDb(bool isAdding)
        {
            if (!ValidateForm()) return;
            if (isAdding)
            {
                CurrentOrder = new Order();
                Core.BicycleEntities.Order.Add(CurrentOrder);
            }
            CurrentOrder.Article = Article.Text;
            CurrentOrder.OrderDate = OrderDatePicker.SelectedDate;
            CurrentOrder.ReceivingDate = DiliveryDatePicker.SelectedDate;
            CurrentOrder.StatusId = CmbStatatus.SelectedValue as int? ?? 0;
            CurrentOrder.PickUpPointId = CmbDeviveryPoint.SelectedValue as int? ?? 0;
            ShowInfo("Заказ изменен!");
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
            if (CurrentOrder == null) return;
            if (MessageBox.Show("Вы уверены, что хотите удалить заказ?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var orderProducts = Core.BicycleEntities.OrderProduct
                        .Where(op => op.OrderId == CurrentOrder.Id)
                        .ToList();
                    foreach (var product in orderProducts)
                    {
                        Core.BicycleEntities.OrderProduct.Remove(product);
                    }
                    Core.BicycleEntities.Order.Remove(CurrentOrder);
                    Core.BicycleEntities.SaveChanges();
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
        }
    }
}
