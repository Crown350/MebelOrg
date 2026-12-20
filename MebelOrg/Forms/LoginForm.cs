using System;
using System.Windows.Forms;
using MebelOrg.Data;
using MebelOrg.Models;

namespace MebelOrg.Forms
{
    /// <summary>
    /// Окно входа. Позволяет авторизоваться по логину и паролю либо перейти
    /// к просмотру товаров в роли гостя.
    /// </summary>
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            Icon = AppResources.GetAppIcon();
            pictureBoxLogo.Image = AppResources.LoadImageSafe("picture.png");
            FormClosed += (s, e) =>
            {
                pictureBoxLogo.Image?.Dispose();
                pictureBoxLogo.Image = null;
            };
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string login = textBoxLogin.Text.Trim();
            string password = textBoxPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Введите логин и пароль.",
                    "Внимание",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                User user = DatabaseHelper.Authenticate(login, password);
                if (user == null)
                {
                    MessageBox.Show(
                        "Неверный логин или пароль. Проверьте введённые данные и повторите попытку.",
                        "Ошибка авторизации",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                OpenMainForm(user);
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private void buttonGuest_Click(object sender, EventArgs e)
        {
            // Гость заходит без авторизации (user == null).
            OpenMainForm(null);
        }

        private void OpenMainForm(User user)
        {
            Hide();
            using (var mainForm = new MainForm(user))
            {
                mainForm.ShowDialog();
            }

            // Возврат на экран входа: очищаем поля и снова показываем окно.
            textBoxLogin.Clear();
            textBoxPassword.Clear();
            Show();
        }

        private void ShowDatabaseError(Exception ex)
        {
            MessageBox.Show(
                "Не удалось подключиться к базе данных.\n\n" +
                "Проверьте строку подключения в файле конфигурации и доступность SQL Server.\n\n" +
                "Подробности: " + ex.Message,
                "Ошибка базы данных",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
