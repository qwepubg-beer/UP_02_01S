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

namespace UP_02_01.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddOrderPage.xaml
    /// </summary>
    public partial class AddOrderPage : Page
    {
        private Orders _currentOrder;
        public AddOrderPage(Orders order = null)
        {
            InitializeComponent();
            _currentOrder = order;
            if (_currentOrder != null)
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
            Article.Text = _currentOrder.article;
            CmbStatatus.SelectedValue = _currentOrder.OrderStatusID;
            CmbDeviveryPoint.SelectedValue = _currentOrder.DeliveryPoint;
            OrderDatePicker.SelectedDate = _currentOrder.OrderDate;
            DiliveryDatePicker.SelectedDate = _currentOrder.DeliveryDate;
        }
        private bool ValidateForm()
        {
            if (Article.Text.Length<50)
            {
                MessageBox.Show("Артикль должен быит меньше 50 символов.");
                return false;
            }
            return true;
        }
        private void SaveProductToDb(bool isAdding)
        {
            if (!ValidateForm()) return;
            if (isAdding)
            {
                _currentOrder = new Orders();
                Core.BicycleEntities.Orders.Add(_currentOrder);
            }
            _currentOrder.article = Article.Text;
            _currentOrder.OrderDate = OrderDatePicker.SelectedDate;
            _currentOrder.DeliveryDate = DiliveryDatePicker.SelectedDate;
            _currentOrder.OrderStatusID = CmbStatatus.SelectedValue as int? ?? 0;
            _currentOrder.DeliveryPointID = CmbDeviveryPoint.SelectedValue as int? ?? 0;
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
            if (_currentOrder == null) return;
            if (MessageBox.Show("Вы уверены, что хотите удалить заказ?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    Core.BicycleEntities.Orders.Remove(_currentOrder);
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
            Article.Clear();
            CmbStatatus.SelectedIndex = -1;
            CmbDeviveryPoint.SelectedIndex = -1;
            OrderDatePicker.SelectedDate = DateTime.Now;
            DiliveryDatePicker.SelectedDate = DateTime.Now;
        }
    }
}
