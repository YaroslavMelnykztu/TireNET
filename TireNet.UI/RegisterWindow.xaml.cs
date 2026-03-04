using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using TireNet.data;

namespace TireNet.UI
{
    /// <summary>
    /// Interaction logic for RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
            List<Person> users = UserRepository.LoadUsers();
            usersList = users;
        }
        List<Person> usersList;
        public RegisterWindow(string theName)
        {
            InitializeComponent();
            TextBox_Name.Text = theName;
        }

        private void TextBox_Name_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Button_Register_Click(object sender, RoutedEventArgs e)
        {
            string name;
            if (!string.IsNullOrWhiteSpace(TextBox_Name.Text))
                name = TextBox_Name.Text;
            else
            {
                MessageBox.Show("Перевірте, будь ласка, Ваш нікнейм", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            
            string email = TextBox_Email.Text;
            if (!Regex.IsMatch(email, @"^[\w\.-]+@[\w\.-]+\.\w{2,}$"))
            {
                MessageBox.Show("Перевірте, будь ласка, Вашу пошту", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            foreach (Person theUser in usersList)
            {
                if (theUser.Name == name || theUser.Email == email)
                {
                    MessageBox.Show("Користувач з такими даними вже існує", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
            }
                string password = PasswordBox_Password.Password;
            if (!Regex.IsMatch(password, @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{8,}$"))
            {
                MessageBox.Show("Перевірте, будь ласка Ваш пароль", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string passwordRepeat = PasswordBox_PasswordRepeat.Password;
            if (passwordRepeat != password)
            {
                MessageBox.Show("Перевірте, будь ласка, Ваш пароль", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            string code = "Au345345";
            UserType role = UserType.User;
            if (string.IsNullOrWhiteSpace(PasswordBox_Code.Password))
            {
                var result = MessageBox.Show("Ви бажаєте зареєструватись в якості звичайного користувача?", "Попередження!", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    Person user = new Person(name, email, password, role);
                    UserRepository.AddUser(user);
                    MessageBox.Show("Ви зареєструвались", "Так!", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else if (result == MessageBoxResult.No)
                    return;
            }
            else if (PasswordBox_Code.Password == code)
            {
                role = UserType.Admin;
                Person user = new Person(name, email, password, role);
                UserRepository.AddUser(user);
                MessageBox.Show("Ви зареєструвались", "Так!", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Перевірте, будь ласка, код для адміна. Якщо не бажаєте зареєструватись у якості адміна, залиште пустим це поле", "Помилка!", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        }
    }
}
