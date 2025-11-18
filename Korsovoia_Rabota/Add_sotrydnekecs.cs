using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Korsovoia_Rabota
{
    public partial class Add_sotrydnekecs : Form
    {
        public Add_sotrydnekecs()
        {
            InitializeComponent();
        }

        private void textBox6_MouseEnter(object sender, EventArgs e)
        {
            if (label6.Visible == false)
            {
                label6.Visible = !label6.Visible;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            sotrydneke sotry = new sotrydneke();
            sotry.Show();
            this.Close();
        }

        // КНОПКА СОХРАНИТЬ - добавляет нового сотрудника в базу данных
        private void button3_Click(object sender, EventArgs e)
        {
         
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Проверяем, что все поля заполнены
                if (string.IsNullOrWhiteSpace(textBoxLogin.Text) ||
                    string.IsNullOrWhiteSpace(textBoxPassword.Text) ||
                    string.IsNullOrWhiteSpace(textBoxNumber.Text) ||
                    string.IsNullOrWhiteSpace(textBoxName.Text) ||
                    string.IsNullOrWhiteSpace(textBoxLast_Name.Text))

                {
                    MessageBox.Show("Пожалуйста, заполните все поля!", "Внимание",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Получаем значения из TextBox'ов
                string login = textBoxLogin.Text;
                string password = textBoxPassword.Text;
                int number = Convert.ToInt32(textBoxNumber.Text);
                string name = textBoxName.Text;
                string last_name = textBoxLast_Name.Text;
                string och_name = textBoxOch.Text;

                // Создаем подключение к базе данных (замените на вашу строку подключения)
                string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=Kors;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;";

                // SQL запрос для вставки данных
                string insertQuery = "INSERT INTO users (login, password, number, Name,Last_Name,Patronymic) VALUES (@login, @password, @number, @name,@last_name,@patronymic)";

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(insertQuery, connection))
                {
                    // Добавляем параметры
                    command.Parameters.AddWithValue("@login", login);
                    command.Parameters.AddWithValue("@password", password);
                    command.Parameters.AddWithValue("@number", number);
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@last_name", last_name);
                    command.Parameters.AddWithValue("@patronymic", och_name);

                    // Открываем подключение и выполняем запрос
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Сотрудник успешно добавлен в базу данных!", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Очищаем поля после успешного сохранения
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить сотрудника.", "Ошибка",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректный номер!", "Ошибка ввода",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Метод для очистки полей после сохранения
        private void ClearFields()
        {
            textBoxLogin.Clear();
            textBoxPassword.Clear();
            textBoxNumber.Clear();
            textBoxName.Clear();
        }

        // Валидация для поля номера (только цифры)
        private void textBoxNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Автоматическое сохранение при нажатии Enter в последнем поле
        private void textBoxName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button3_Click(sender, e);
            }
        }

        private void textBoxLast_Name_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBoxNumber_MouseEnter(object sender, EventArgs e)
        {
            if(label6.Visible == false)
            {
                label6.Visible = true;
            }
        }
    }
}