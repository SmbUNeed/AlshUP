using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AlshUP.Views
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public string LoginText { get; set; } = "";
        public string Password { get; set; } = "";
        public LoginPage()
        {
            InitializeComponent();
            Init();
        }

        private void Init(){
            LoginSP.Width = 200;
            LoginSP.Children.Clear();
            LoginSP.Children.Add(new TextBlock { Text = "Вход", FontSize = 20, HorizontalAlignment = HorizontalAlignment.Center });
            LoginSP.Children.Add(AddField("Логин", nameof(LoginText)));
            LoginSP.Children.Add(AddField("Пароль", nameof(Password)));

            var bLogin = new Button { Content = "Войти" };
            bLogin.Click += (s, e) => Login();
            LoginSP.Children.Add(bLogin);

            var bView = new Button { Content = "В каталог" };
            bView.Click += (s, e) => GoCatalog();
            LoginSP.Children.Add(bView);
        }

        private StackPanel AddField(string text, string name){
            StackPanel sp = new StackPanel();
            sp.Children.Add(
                new TextBlock { Text = text }    
            );
            var tb = new TextBox();
            tb.SetBinding(TextBox.TextProperty, new Binding(name) { Source = this, UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged });

            sp.Children.Add(tb);

            return sp;
        }

        private void Login() {
            if (ShowIfTrue(string.IsNullOrWhiteSpace(LoginText), "Введите логин!")) return;
            if (ShowIfTrue(string.IsNullOrWhiteSpace(Password), "Введите пароль!")) return;

            var user = Core.Context.Users.FirstOrDefault(u => u.Login == LoginText);

            if (ShowIfTrue(user == null, "Неверный логин или пароль")) return;
            if (ShowIfTrue(user!.Password != Password, "Неверный логин или пароль")) return;

            Session.CurrentUser = user;
            GoCatalog();
        }

        private void GoCatalog() {
            NavigationService.Navigate(new CatalogPage());
        }

        private bool ShowIfTrue(bool p, string message){
            if (p) {
                MessageBox.Show(message);
            }
            return p;
        }
    }
}
