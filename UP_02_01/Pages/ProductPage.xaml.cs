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
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        public ObservableCollection<Product> Products { get; set; }
        MainWindow MainWindow = Application.Current.MainWindow as MainWindow;
        public ProductPage()
        {
            InitializeComponent();
            load();
            loadMenu();
        }
        private void loadMenu()
        {
            if (Core.AuthUsers != null)
            {
                switch(Core.AuthUsers.RoleId)
                {
                    case 1:
                        AdminMenu.Visibility = Visibility.Visible;
                        GoToAddWindow.Visibility = Visibility.Visible;
                        GoToEditWindow.Visibility = Visibility.Visible;
                        break;
                    case 2:
                        AdminMenu.Visibility = Visibility.Visible; break;
                    case 3:break;
                }
            }
            else
            {

            }
        }
        private void load()
        {
            Products = new ObservableCollection<Product>(Core.BicycleEntities.Product.Where(a => !a.IsDeleted).ToList());   
            ProductsListView.ItemsSource = Products;
        }
        private void DiscountProductComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DiscountProductComboBox.SelectedItem != null)
            {
                switch (DiscountProductComboBox.SelectedIndex)
                {
                    case 0: ProductsListView.ItemsSource = Products; break;
                    case 1: ProductsListView.ItemsSource = Products.Where(a => a.Discount < 12).ToList(); break;
                    case 2: ProductsListView.ItemsSource = Products.Where(a => a.Discount < 19 && a.Discount >= 12).ToList(); break;
                    case 3: ProductsListView.ItemsSource = Products.Where(a => a.Discount > 19).ToList(); break;
                }
            }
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
                    case 2: ProductsListView.ItemsSource = Products.OrderByDescending(a => a.InStock).ToList(); break;
                    case 3: ProductsListView.ItemsSource = Products.OrderBy(a => a.InStock).ToList(); break;
                    case 4: ProductsListView.ItemsSource = Products.OrderByDescending(a => a.Discount).ToList(); break;
                    case 5: ProductsListView.ItemsSource = Products.OrderBy(a => a.Discount).ToList(); break;
                }
            }
        }
        private void GoToEditPage_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsListView.SelectedItem != null) {
                MainWindow.MainFrame.NavigationService.Navigate(new AddProductPage(ProductsListView.SelectedItem as Product));
            }
        }
        private void GoToAddWindow_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.MainFrame.NavigationService.Navigate(new AddProductPage(null));
        }
    }
}

