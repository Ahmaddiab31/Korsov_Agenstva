using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Korsovoia_Rabota
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string login = loginTextBox.Text;
            string password = passwordTextBox.Text;
            string selectedRole = roleComboBox.SelectedItem?.ToString();

            // Проверяем, что выбрана роль
            if (string.IsNullOrEmpty(selectedRole))
            {
                MessageBox.Show("Выберите роль!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=Kors;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;";

            string query = @"SELECT COUNT(*) FROM users 
                   WHERE login = @Login AND password = @Password AND number = @RoleNumber";

            try
            {
                using (System.Data.SqlClient.SqlConnection connection = new System.Data.SqlClient.SqlConnection(connectionString))
                {
                    using (System.Data.SqlClient.SqlCommand command = new System.Data.SqlClient.SqlCommand(query, connection))
                    {
                        int roleNumber = ConvertRoleToNumber(selectedRole);

                        command.Parameters.AddWithValue("@Login", login);
                        command.Parameters.AddWithValue("@Password", password);
                        command.Parameters.AddWithValue("@RoleNumber", roleNumber);

                        connection.Open();
                        int count = (int)command.ExecuteScalar();

                        if (count > 0)
                        {
                            string userName = GetUserName(connectionString, login);
                            MessageBox.Show($"Успешный вход!\nДобро пожаловать, {userName}!\nРоль: {selectedRole}",
                                          "Авторизация", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // СОХРАНЯЕМ ДАННЫЕ В СЕССИИ
                            UserSession.LoginUser(login, selectedRole);

                            // Открываем главную страницу
                            Mainpage mainpage = new Mainpage();
                            mainpage.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Неверный логин, пароль или роль!", "Ошибка авторизации",
                                          MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void togglePasswordButton_Click(object sender, EventArgs e)
        {
            if (passwordTextBox.PasswordChar == '●')
            {
                passwordTextBox.PasswordChar = '\0';
                togglePasswordButton.Text = "🔒";
                togglePasswordButton.BackColor = Color.LightGray;
            }
            else
            {
                passwordTextBox.PasswordChar = '●';
                togglePasswordButton.Text = "👁";
                togglePasswordButton.BackColor = SystemColors.ButtonFace;
            }
        }

        private void loginTextBox_TextChanged(object sender, EventArgs e)
        {
            ValidateForm();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            ValidateForm();
        }

        private void ValidateForm()
        {
            bool isLoginValid = !string.IsNullOrWhiteSpace(loginTextBox.Text);
            bool isPasswordValid = !string.IsNullOrWhiteSpace(passwordTextBox.Text);
            bool isRoleSelected = roleComboBox.SelectedItem != null;

            if (isLoginValid && isPasswordValid && isRoleSelected)
            {
                submitButton.Enabled = true;
                statusLabel.Text = "Форма заполнена корректно";
                statusLabel.ForeColor = Color.Green;
            }
            else
            {
                submitButton.Enabled = false;
                statusLabel.Text = "Заполните все поля";
                statusLabel.ForeColor = Color.Red;
            }
        }

        private int ConvertRoleToNumber(string role)
        {
            switch (role)
            {
                case "Администратор": return 2;
                case "Оператор": return 1;
                
                default: return 0;
            }
        }

        private string GetUserName(string connectionString, string login)
        {
            string query = "SELECT login FROM users WHERE login = @Login";

            try
            {
                using (System.Data.SqlClient.SqlConnection connection = new System.Data.SqlClient.SqlConnection(connectionString))
                {
                    using (System.Data.SqlClient.SqlCommand command = new System.Data.SqlClient.SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Login", login);
                        connection.Open();
                        var result = command.ExecuteScalar();
                        return result?.ToString() ?? login;
                    }
                }
            }
            catch
            {
                return login;
            }
        }

        // При загрузке формы очищаем сессию (на случай, если пользователь вернулся)
        private void Form1_Load(object sender, EventArgs e)
        {
            UserSession.Logout();
        }
    }
}