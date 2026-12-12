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

namespace UP_02_01.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        MainWindow MainWindow = Application.Current.MainWindow as MainWindow;
        public AuthPage()
        {
            InitializeComponent();
        }
        private bool Enter(string login, string password)
        {
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин или пароль");
                return false;
            }
            var user = Core.ToyEntities.User.AsNoTracking().FirstOrDefault(u => u.Login == login && u.Password == password);
            if (user == null)
            {
                MessageBox.Show("Пользователь с такими данными не найден!");
                return false;
            }
            else
            {
                Core.AuthUsers = user;
                return true;
            }
        }
        /// <summary>
        /// Вызывает метод основного окна,если авторизация прошла успешно
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EnterBtn_Click(object sender, RoutedEventArgs e)
        {
            if(Enter(loginText.Text, passwordText.Password))
            {
                MainWindow.showMenu();
            }          
        }
    }
}
