using AlshUP.Views;
using System.ComponentModel;
using System.Runtime.CompilerServices;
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

namespace AlshUP
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private string _username = "Гость";
        public string Username { get => _username; set { _username = value; OnPropertyChanged(); } }
        public MainWindow()
        {
            InitializeComponent();

            MainFrame.Navigated += Navigated;
            MainFrame.Navigated += ButtonChange;
            MainFrame.Navigate(new LoginPage());

            UsernameTB.SetBinding(
                TextBlock.TextProperty,
                new Binding(nameof(Username))
                {
                    Source = this,
                    Mode = BindingMode.OneWay
                });

            Session.OnUserChanged += u =>
            {
                Username = u?.FullName ?? "Гость";
                ButtonChange(new(), null);
            };

            LoginBtn.Click += (s, e) => MainFrame.Navigate(new LoginPage());
            LoginBtn.Content = "Вход";
        }

        private void Navigated(object sender, NavigationEventArgs e) {
            if (e.Content is Page page){
                Title = page.Title;
            }
        }

        private void ButtonChange(object sender, NavigationEventArgs e) {
            if (MainFrame.Content is LoginPage) LoginBtn.Visibility = Visibility.Hidden;
            else LoginBtn.Visibility = Visibility.Visible;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null!)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}