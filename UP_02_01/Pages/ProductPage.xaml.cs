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
using UP_02_01.Windows;

namespace UP_02_01.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        public ObservableCollection<Products> Products { get; set; }
        public ProductPage()
        {
            InitializeComponent();
            load();
            loadMenu();
        }
        private void loadMenu()
        {
            AdminMenu.Visibility = Visibility.Visible;
            if(Core.AuthUsers.RoleID==1) { GoToAddWindow.Visibility = Visibility.Visible; GoToEditWindow.Visibility = Visibility.Visible; }
        }
        private void load()
        {
            Products = new ObservableCollection<Products>(Core.BicycleEntities.Products.Where(a => a.IsActive).ToList());
            TypeProductComboBox.ItemsSource = Core.BicycleEntities.Product_Category.ToList();   
            ProductsListView.ItemsSource = Products;
        }
        private void TypeProductComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var item = TypeProductComboBox.SelectedItem as Product_Category;
            ProductsListView.ItemsSource = Products.Where(a => a.CategoryID == item.Category_Product_ID).ToList();
        }

        private void Search_SelectionChanged(object sender, RoutedEventArgs e)
        {
            ProductsListView.ItemsSource = Products.Where(a => a.Name.Contains(Search.Text)).ToList();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SortComboBox.SelectedItem != null)
            {
                switch (SortComboBox.SelectedIndex)
                {
                    case 0: ProductsListView.ItemsSource = Products.OrderByDescending(a => a.Price).ToList(); break;
                    case 1: ProductsListView.ItemsSource = Products.OrderBy(a => a.Price).ToList(); break;
                }
            }
        }

        private void GoToEditPage_Click(object sender, RoutedEventArgs e)
        {
            if (EditAddProduct._isWindowOpen)
            {
                MessageBox.Show("Окно редактирования уже открыто. Закройте его, чтобы продолжить.",
                                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            Products selectedProduct = ProductsListView.SelectedItem as Products;
            if (selectedProduct != null)
            {
                var editWindow = new EditAddProduct(selectedProduct);
                editWindow.ShowDialog();
            }
        }

        private void GoToAddWindow_Click(object sender, RoutedEventArgs e)
        {
            if (EditAddProduct._isWindowOpen)
            {
                MessageBox.Show("Окно редактирования уже открыто. Закройте его, чтобы продолжить.",
                                "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var editWindow = new EditAddProduct(null);
            editWindow.ShowDialog();
        }
    }
}

