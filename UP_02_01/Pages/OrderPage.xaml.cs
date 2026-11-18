using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace UP_02_01.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        public ObservableCollection<Orders> Orders { get; set; }
        public OrderPage()
        {
            InitializeComponent();
        }
        private void load()
        {
            Orders = new ObservableCollection<Orders>(Core.BicycleEntities.Orders.ToList());
            OrdersListView.ItemsSource = Orders;
        }
        private void loadMenu()
        {
            if (Core.AuthUsers.RoleID == 1) { AdminMenu.Visibility = Visibility.Visible; }
        }
        private void GoToEditWindow_Click(object sender, RoutedEventArgs e)
        {

        }

        private void GoToAddWindow_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
