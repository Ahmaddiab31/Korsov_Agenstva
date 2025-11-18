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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Korsovoia_Rabota
{
    public partial class Klent_open : Form
    {
        private int recordId;
        private DataRowView recordData;

        // Конструктор для редактирования существующей записи
        public Klent_open(int id, DataRowView data)
        {
            InitializeComponent();
            recordId = id;
            recordData = data;
            LoadRecordData();
        }

        // Конструктор для создания новой записи (если нужно)
        public Klent_open()
        {
            InitializeComponent();
            recordId = -1; // -1 означает новую запись
        }

        // Загрузка данных записи в форму
        private void LoadRecordData()
        {
            try
            {
                if (recordData != null)
                {
                    // Заполняем TextBox'ы данными из выбранной записи
                    textBoxLast_Name.Text = recordData["Last_name"]?.ToString() ?? "";
                    textBoxName.Text = recordData["Name"]?.ToString() ?? "";
                    textBoxOch.Text = recordData["Patronymic"]?.ToString() ?? "";
                    textBoxEmployee.Text = recordData["Name_Employee"]?.ToString() ?? "";

                    // Заполняем даты - ИСПРАВЛЕНО: используем правильные имена контролов
                    if (recordData["Data_Order"] != DBNull.Value)
                        textBoxDate_in.Text = Convert.ToDateTime(recordData["Data_Order"]).ToString("yyyy-MM-dd");

                    if (recordData["Data_Completion"] != DBNull.Value)
                        textBoxData_out.Text = Convert.ToDateTime(recordData["Data_Completion"]).ToString("yyyy-MM-dd");

                    // Заполняем оплату и информацию
                    textBoxCach.Text = recordData["Payment"]?.ToString() ?? "";
                    textBoxText.Text = recordData["Info"]?.ToString() ?? "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        // Кнопка Сохранить изменения
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверяем обязательные поля
                if (string.IsNullOrWhiteSpace(textBoxLast_Name.Text) ||
                    string.IsNullOrWhiteSpace(textBoxName.Text) ||
                    string.IsNullOrWhiteSpace(textBoxEmployee.Text))
                {
                    MessageBox.Show("Заполните обязательные поля: Фамилия, Имя, Сотрудник");
                    return;
                }

                // Проверяем даты
                if (!DateTime.TryParse(textBoxDate_in.Text, out DateTime orderDate))
                {
                    MessageBox.Show("Неверный формат даты заказа!");
                    return;
                }

                // Обновляем запись в базе данных
                UpdateRecordInDatabase();

                MessageBox.Show("Данные успешно обновлены!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        // Обновление записи в базе данных - ИСПРАВЛЕННАЯ ВЕРСИЯ
        private void UpdateRecordInDatabase()
        {
            string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=kors;Integrated Security=true;TrustServerCertificate=true;Encrypt=false;";

            string updateQuery = @"UPDATE Klent SET 
                                 Last_name = @LastName,
                                 Name = @Name,
                                 Patronymic = @Patronymic,
                                 Name_Employee = @Employee,
                                 Data_Order = @OrderDate,
                                 Data_Completion = @CompletionDate,
                                 Payment = @Payment,
                                 Info = @Info
                                 WHERE id = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(updateQuery, connection))
            {
                // Преобразуем даты из TextBox
                DateTime orderDate = DateTime.Parse(textBoxDate_in.Text);
                DateTime? completionDate = null;

                if (!string.IsNullOrWhiteSpace(textBoxData_out.Text) && DateTime.TryParse(textBoxData_out.Text, out DateTime tempDate))
                {
                    completionDate = tempDate;
                }

                // Преобразуем оплату в число
                int? payment = null;
                if (!string.IsNullOrWhiteSpace(textBoxCach.Text) && int.TryParse(textBoxCach.Text, out int tempPayment))
                {
                    payment = tempPayment;
                }

                command.Parameters.AddWithValue("@LastName", textBoxLast_Name.Text);
                command.Parameters.AddWithValue("@Name", textBoxName.Text);
                command.Parameters.AddWithValue("@Patronymic", string.IsNullOrWhiteSpace(textBoxOch.Text) ? (object)DBNull.Value : textBoxOch.Text);
                command.Parameters.AddWithValue("@Employee", textBoxEmployee.Text);
                command.Parameters.AddWithValue("@OrderDate", orderDate);
                command.Parameters.AddWithValue("@CompletionDate", completionDate ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Payment", payment ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Info", string.IsNullOrWhiteSpace(textBoxText.Text) ? (object)DBNull.Value : textBoxText.Text);
                command.Parameters.AddWithValue("@Id", recordId);

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected == 0)
                {
                    throw new Exception("Запись не была обновлена.");
                }
            }
        }

        // Кнопка Отмена/Закрыть
        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        // Валидация для поля оплаты (только цифры)
        private void textBoxCach_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
 
    }
}