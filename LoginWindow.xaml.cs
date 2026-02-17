using demo3.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace demo3
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик входа в систему с проверкой учетных данных
        /// </summary>
        private async void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var login = TxtLogin.Text?.Trim();
                var password = TxtPassword.Password;

                // Проверка введенных данных
                if (string.IsNullOrWhiteSpace(login))
                {
                    MessageBox.Show(
                        "Поле 'Логин' не может быть пустым.\n\n" +
                        "Пожалуйста, введите логин для входа в систему.",
                        "Ошибка ввода",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    TxtLogin.Focus();
                    return;
                }

                Пользователи? user = null;
                try
                {
                    using var context = new Dolgdemo3Context();
                    user = await context.Пользователиs
                        .Include(u => u.РольСотрудникаNavigation)
                        .FirstOrDefaultAsync(u => u.Логин == login && u.Пароль == password);
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException dbEx)
                {
                    MessageBox.Show(
                        $"Ошибка подключения к базе данных.\n\n" +
                        $"Детали: {dbEx.Message}\n\n" +
                        "Проверьте подключение к серверу базы данных и повторите попытку.",
                        "Ошибка подключения к базе данных",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    return;
                }
                catch (Exception dbEx)
                {
                    MessageBox.Show(
                        $"Ошибка при работе с базой данных.\n\n" +
                        $"Детали: {dbEx.Message}\n\n" +
                        "Если ошибка повторяется, обратитесь к администратору системы.",
                        "Ошибка базы данных",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    return;
                }

                if (user != null)
                {
                    var main = new MainWindow(user);
                    main.Show();
                    Close();
                }
                else
                {
                    MessageBox.Show(
                        "Неверный логин или пароль.\n\n" +
                        "Проверьте правильность введенных данных и повторите попытку.\n" +
                        "Убедитесь, что включена правильная раскладка клавиатуры и отключен Caps Lock.",
                        "Ошибка авторизации",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    TxtPassword.Clear();
                    TxtLogin.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Произошла непредвиденная ошибка при входе в систему.\n\n" +
                    $"Детали: {ex.Message}\n\n" +
                    "Если ошибка повторяется, обратитесь к администратору системы.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void BtnGuest_Click(object sender, RoutedEventArgs e)
        {
            var guest = new Пользователи
            {
                IdСотрудника = -1,
                Фио = "Гость",
                Логин = "guest",
                Пароль = "",
                РольСотрудникаNavigation = new РолиПользователей { Название = "Guest" }
            };
            var main = new MainWindow(guest);
            main.Show();
            Close();
        }
    }
}