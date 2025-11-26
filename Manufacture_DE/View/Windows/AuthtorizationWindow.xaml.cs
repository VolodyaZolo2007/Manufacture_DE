using Manufacture_DE.Model;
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

namespace Manufacture_DE.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для AuthtorizationWindow.xaml
    /// </summary>
    public partial class AuthtorizationWindow : Window
    {
        int failedEntryCount = 0;
        public AuthtorizationWindow()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(LoginTb.Text) || string.IsNullOrEmpty(PassworPb.Password))
            {
                MessageBox.Show("Заполните все поля!","предупреждение", MessageBoxButton.OK,MessageBoxImage.Exclamation);
            }
            else
            {
                App.CurrentUser = App.context.User.FirstOrDefault(u => u.Login == LoginTb.Text && 
                u.Password == PassworPb.Password);

                if (App.CurrentUser != null)
                {
                    CaptchaWindow captchaWindow = new CaptchaWindow();
                    if (captchaWindow.ShowDialog() == true)
                    {
                        //Авторизация
                        if (App.CurrentUser.RoleId == 1)
                        {
                            AdministrattorWindow administrattorWindow = new AdministrattorWindow();
                            administrattorWindow.Show();
                        }
                        else
                        {
                            UserWindow userWindow = new UserWindow();   
                            userWindow.Show();
                        }

                        Close();
                    }
                    else
                    {
                        //блокирвока
                    }
                }
                else
                {
                        //блокирвока
                        string login = App.context.User.FirstOrDefault(systemUser => systemUser.Login == LoginTb.Text).Login;

                    if (string.IsNullOrEmpty(login))
                    {
                        MessageBox.Show($"Введен неправильный логин или пароль.","предупреждение",MessageBoxButton.OK,MessageBoxImage.Warning);
                    }
                    else
                    {
                        //Подсчет не удачных попыток
                        failedEntryCount++;
                        MessageBox.Show($"Введен неправильный пароль.Осталось попыток: {failedEntryCount} из 3","предупреждение",MessageBoxButton.OK,MessageBoxImage.Warning);

                    }
                        if (failedEntryCount == 3)
                    {
                        MessageBox.Show($"ПОльзователь заблокирован","Информация",MessageBoxButton.OK,MessageBoxImage.Information);
                        failedEntryCount = 0;
                        User userToBook = App.context.User.FirstOrDefault(systemUser => systemUser.Login == LoginTb.Text);
                        userToBook.IsBlocked = true;
                        App.context.SaveChanges();
                    }

                }
            }
        }
    }
}
