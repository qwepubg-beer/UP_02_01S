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
using static UP_02_01.Messedge;
namespace UP_02_01.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddOrderPage.xaml
    /// </summary>
    public partial class AddOrderPage : Page
    {
        private Orders CurrentOrder;
        public AddOrderPage(Orders order = null)
        {
            InitializeComponent();
            CurrentOrder = order;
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
        }
        private void LoadComboBoxes()
        {
            CmbStatatus.ItemsSource = Core.BicycleEntities.Product_Category.ToList();
            CmbDeviveryPoint.ItemsSource = Core.BicycleEntities.Manufactorer.ToList();
        }
        private void LoadProductData()
        {
            Article.Text = CurrentOrder.article;
            CmbStatatus.SelectedValue = CurrentOrder.OrderStatusID;
            CmbDeviveryPoint.SelectedValue = CurrentOrder.DeliveryPoint;
            OrderDatePicker.SelectedDate = CurrentOrder.OrderDate;
            DiliveryDatePicker.SelectedDate = CurrentOrder.DeliveryDate;
        }
        private bool ValidateForm()
        {
            if (Article.Text.Length<50)
            {
                ShowError("Артикль должен быит меньше 50 символов.");
                return false;
            }
            return true;
        }
        private void SaveProductToDb(bool isAdding)
        {
            if (!ValidateForm()) return;
            if (isAdding)
            {
                CurrentOrder = new Orders();
                Core.BicycleEntities.Orders.Add(CurrentOrder);
            }
            CurrentOrder.article = Article.Text;
            CurrentOrder.OrderDate = OrderDatePicker.SelectedDate;
            CurrentOrder.DeliveryDate = DiliveryDatePicker.SelectedDate;
            CurrentOrder.OrderStatusID = CmbStatatus.SelectedValue as int? ?? 0;
            CurrentOrder.DeliveryPointID = CmbDeviveryPoint.SelectedValue as int? ?? 0;
            ShowInfo("Заказ сохранен.")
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
                    Core.BicycleEntities.Orders.Remove(CurrentOrder);
                    Core.BicycleEntities.SaveChanges();
                    ShowInfo("Заказ удален.");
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
