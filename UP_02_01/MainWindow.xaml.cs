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
using UP_02_01.Pages;

namespace UP_02_01
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            showMenu();
        }
        public void showMenu()
        {
            if (Core.AuthUsers !=null)
            {       
                switch (Core.AuthUsers.RoleID)
                {
                    case 1:
                        Product.Visibility= Visibility.Visible;
                        Order.Visibility = Visibility.Visible;
                        addMenu();
                        break;
                    case 2:
                        Product.Visibility = Visibility.Visible; 
                        Order.Visibility = Visibility.Visible;
                        addMenu();
                        break;
                    case 3:
                        Product.Visibility = Visibility.Visible;
                        addMenu();
                        break;
                }
            }
            {
                MainFrame.NavigationService.Navigate(new AuthPage());
            }
        }
        private void MainFrame_Navigating(object sender, NavigatingCancelEventArgs e)
        {
            if (MainFrame.Content is ITrackChanges currentPage)
            {
                if (currentPage.HasUnsavedChanges())
                {
                    var result = MessageBox.Show("У вас есть несохраненные изменения! Вы уверены, что хотите покинуть страницу? Все несохраненные данные будут потеряны.", "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                    if (result == MessageBoxResult.No)
                    {
                        e.Cancel = true;
                    }
                }
            }
        }
        private void addMenu()
        {
            TB_UserName.Text = Core.AuthUsers.FIO;
            TB_UserName.Visibility = Visibility.Visible;
            Exit.Visibility = Visibility.Visible;
        }
        private void putAwayMenu()
        {
            Product.Visibility = Visibility.Collapsed;
            Order.Visibility = Visibility.Collapsed;
        }
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Закрыть приложение?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
                this.Close();
        }
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Выйти из аккаунта?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                if (Core.AuthUsers is null)
                {
                    MainFrame.NavigationService.Navigate(new AuthPage());
                }
                else
                {
                    Core.AuthUsers = null;
                    putAwayMenu();
                    TB_UserName.Visibility = Visibility.Collapsed;
                    Exit.Visibility = Visibility.Collapsed;
                    MainFrame.NavigationService.Navigate(new AuthPage());
                }
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.NavigationService.CanGoBack) { MainFrame.NavigationService.GoBack(); }
        }
        private void Order_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.NavigationService.Navigate(new OrderPage());
        }

        private void Product_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.NavigationService.Navigate(new ProductPage());
        }
    }
}
