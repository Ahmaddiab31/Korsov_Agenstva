using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Korsovoia_Rabota
{
    public partial class Add_Klente : Form
    {
        public Add_Klente()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        { 
            Klente klente = new Klente();
            klente.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверяем, что все поля заполнены
                if (string.IsNullOrWhiteSpace(textBoxEmployee.Text) ||
                    string.IsNullOrWhiteSpace(textBoxDate_in.Text) ||
                    string.IsNullOrWhiteSpace(textBoxData_out.Text) ||
                    string.IsNullOrWhiteSpace(textBoxName.Text) ||
                    string.IsNullOrWhiteSpace(textBoxLast_Name.Text) ||
                    string.IsNullOrWhiteSpace(textBoxCach.Text) || 
                    string.IsNullOrWhiteSpace(textBoxText.Text))   
                {
                    MessageBox.Show("Пожалуйста, заполните все поля!", "Внимание",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Получаем значения из TextBox'ов
                string Employee = textBoxEmployee.Text;
                string info = textBoxText.Text;
                int cach = Convert.ToInt32(textBoxCach.Text); // преобразуем в число
                DateTime dateIn = DateTime.Parse(textBoxDate_in.Text).Date;
                DateTime dateOut = DateTime.Parse(textBoxData_out.Text).Date;
                string name = textBoxName.Text;
                string last_name = textBoxLast_Name.Text;
                string och_name = textBoxOch.Text;

                // Создаем подключение к базе данных
                string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=kors;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;";

                // SQL запрос для вставки данных (исправлены названия столбцов по вашей таблице)
                string insertQuery = @"INSERT INTO Klent (Name_Employee, Data_Order, Data_Completion, Name, Last_name, Patronymic, Payment, Info) 
                              VALUES (@employee, @date_in, @date_out, @name, @last_name, @patronymic, @cach, @info)";

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(insertQuery, connection))
                {
                    // Добавляем параметры
                    command.Parameters.AddWithValue("@employee", Employee);
                    command.Parameters.AddWithValue("@date_in", dateIn);
                    command.Parameters.AddWithValue("@date_out", dateOut);
                    command.Parameters.AddWithValue("@name", name);
                    command.Parameters.AddWithValue("@last_name", last_name);
                    command.Parameters.AddWithValue("@patronymic", och_name);
                    command.Parameters.AddWithValue("@cach", cach); // добавлен параметр оплаты
                    command.Parameters.AddWithValue("@info", info); // добавлен параметр информации

                    // Открываем подключение и выполняем запрос
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Данные успешно добавлены в базу данных!", "Успех",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Очищаем поля после успешного сохранения
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось добавить данные.", "Ошибка",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Пожалуйста, введите корректные числовые значения для оплаты и даты в правильном формате! (например: 2024-01-15)", "Ошибка ввода",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Метод для очистки полей после сохранения (ИСПРАВЛЕННЫЙ)
        private void ClearFields()
        {
            textBoxEmployee.Clear();
            textBoxDate_in.Clear();
            textBoxData_out.Clear();
            textBoxName.Clear();
            textBoxLast_Name.Clear();
            textBoxOch.Clear();
            textBoxCach.Clear();
            textBoxText.Clear();
        }

        // Валидация для поля оплаты (только цифры)
        private void textBoxCach_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Автоматическое сохранение при нажатии Enter в последнем поле
        private void textBoxText_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button3_Click(sender, e);
            }
        }

    }
}
