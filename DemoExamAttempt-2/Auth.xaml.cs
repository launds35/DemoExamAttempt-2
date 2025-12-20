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
using DemoExamAttempt_2.Models;
using DemoExamAttempt_2;

namespace DemoExamAttempt_2
{
    /// <summary>
    /// Interaction logic for Auth.xaml
    /// </summary>
    public partial class Auth : Window
    {
        public Auth()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MainWindow wnd = new MainWindow(null);
            wnd.Closed += (s, args) => this.Show();
            this.Hide();
            wnd.Show();
        }

        private void AuthButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.ToString();
            string pwd = PwdBox.Password.ToString();

            if (login != "" | pwd != "")
            {
                User user = Crud.Auth(login, pwd);
                if (user == null)
                {
                    MessageBox.Show("Введен неправильный логин или пароль.");
                    return;
                }
                PwdBox.Clear();
                pwd = null;

                MainWindow wnd = new MainWindow(user);
                wnd.Closed += (s, args) => this.Show();
                this.Hide();
                wnd.Show();
            }
            else
            {
                MessageBox.Show("Ничего не введено");
                return;

            }

        }
    }
}
