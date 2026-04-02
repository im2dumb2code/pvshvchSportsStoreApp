using System;
using System.Linq;
using System.Windows;

namespace pvshvchSportsStoreApp
{
    public partial class MainWindow : Window
    {


        //Создаём контекст бд
        private SportsStoreAppDB_Entities db = new SportsStoreAppDB_Entities();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            // Проверка полей
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                ShowError("Введите email");
                return;
            }

            if (txtPassword.Password == "")
            {
                ShowError("Введите пароль");
                return;
            }

            try
            {
                // Ищем пользователя в базе
                var user = db.Users.FirstOrDefault(u => u.Email == txtUsername.Text);

                if (user == null)
                {
                    ShowError("Пользователь не найден");
                    return;
                }

                // Проверяем пароль
                if (user.PasswordHash == txtPassword.Password)
                {
                    // Успешный вход
                    MessageBox.Show($"Добро пожаловать, {user.Email}!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);

                    // Открываем главное окно
                    var mainWindow = new ProductManagementWindow();
                    mainWindow.Show();

                    // Закрываем окно авторизации
                    this.Close();
                }
                else
                {
                    ShowError("Неверный пароль");
                }
            }


            catch (Exception ex)
            {
                ShowError("Ошибка подключения к БД: " + ex.Message);
            }
        }

        private void Hyperlink_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Здесь будет открываться окно регистрации", "Регистрация");
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            errorBorder.Visibility = Visibility.Visible;
        }
    }
}