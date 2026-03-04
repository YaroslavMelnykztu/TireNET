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
using System.Windows.Shapes;
using System.Text.RegularExpressions;
using TireNet.data;

namespace TireNet.UI
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            List<Person> users = UserRepository.LoadUsers();
            usersList = users;
        }
        List<Person> usersList;
        bool success = false;
        private Person CurrentUser; 

        public Person LoggedUser
        {
            get
            {
                if (success)
                    return CurrentUser;
                else
                    return null;
            }
        }
        private void Button_Register_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(TextBox_Name.Text))
            {
                string name = TextBox_Name.Text;
                RegisterWindow windowName = new RegisterWindow(name);
                windowName.Show();
            }
            else
            {
                RegisterWindow window = new RegisterWindow();
                window.Show();
            }
        }
        private void Button_Login_Click(object sender, RoutedEventArgs e)
        {
            string name = TextBox_Name.Text;
            string password = PasswordBox_Password.Password;
            foreach (Person theUser in usersList)
            {
                if (name == theUser.Name && password == theUser.Password)
                {
                    CurrentUser = theUser;
                    success = true;
                    this.DialogResult = true;
                    this.Close();
                    return;
                }
            }
            MessageBox.Show("Ви ввели неправильний нікнейм чи пароль", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
