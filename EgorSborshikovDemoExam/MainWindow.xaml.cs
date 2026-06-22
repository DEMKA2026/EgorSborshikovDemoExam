using EgorSborshikovDemoExam.BDModel;
using EgorSborshikovDemoExam.Windows;
using System.Linq;
using System.Windows;


namespace EgorSborshikovDemoExam
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DemoEntity context;

        public MainWindow()
        {
            InitializeComponent();
            context = new DemoEntity();
        }
        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            string enteredLogin = tbLogin.Text.Trim();
            string enteredPassword = pbPassword.Password;
            User current = FindUser(enteredLogin, enteredPassword);
            if (current == null)
            {
                ShowError();
                return;
            }

            OpenProductsPage(current);
        }
        private User FindUser(string login, string password)
        {
            User result = context.User
                .FirstOrDefault(u =>
                    u.Login == login &&
                    u.Password == password);

            return result;
        }
        private void ShowError()
        {
            MessageBox.Show(
                "Неверный логин или пароль",
                "Ошибка входа",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        private void OpenProductsPage(User user)
        {
            ProductsWindows window = new ProductsWindows(user);

            window.Show();

            Close();
        }
        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            OpenProductsPage(null);
        }
    }
}