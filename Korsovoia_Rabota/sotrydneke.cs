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
    public partial class sotrydneke : Form
    {
        public sotrydneke()
        {
            InitializeComponent();
            CheckAuthorization();
            CheckAccess();
        }

        private void CheckAuthorization()
        {
            if (!UserSession.IsLoggedIn)
            {
                MessageBox.Show("Вы не авторизованы!", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
        }

        private void CheckAccess()
        {
            if (!UserSession.HasAccessToEmployees())
            {
                MessageBox.Show("У вас нет доступа к управлению сотрудниками!", "Доступ запрещен",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add_sotrydnekecs add_Sotrydnekecs = new Add_sotrydnekecs();
            add_Sotrydnekecs.Show();
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Mainpage mainpage = new Mainpage();
            mainpage.Show();
            this.Close();
        }

        private void usersBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void usersBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        private void sotrydneke_Load(object sender, EventArgs e)
        {
            // Загружаем данные в таблицу
            this.usersTableAdapter.Fill(this.dataSet5.users);

            // Разрешаем редактирование
            usersDataGridView.ReadOnly = false;
            usersDataGridView.AllowUserToAddRows = true;
            usersDataGridView.AllowUserToDeleteRows = true;
        }

        // КНОПКА СОХРАНИТЬ - ОСНОВНОЙ МЕТОД
        private void button2_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        // Кнопка Удалить
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (usersBindingSource.Current == null)
                {
                    MessageBox.Show("Выберите запись для удаления.");
                    return;
                }

                DataRowView rowView = (DataRowView)usersBindingSource.Current;
                string userName = rowView["Name"].ToString();

                DialogResult result = MessageBox.Show(
                    $"Удалить сотрудника: {userName}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // Проверяем, есть ли DeleteCommand
                    if (usersTableAdapter.Adapter.DeleteCommand == null)
                    {
                        // Если нет команды удаления - используем прямое SQL
                        int userId = Convert.ToInt32(rowView["id"]);
                        DeleteUserDirectly(userId);
                    }
                    else
                    {
                        // Используем стандартный способ
                        usersBindingSource.RemoveCurrent();
                        SaveData(); // Сохраняем изменения после удаления
                    }

                    MessageBox.Show("Сотрудник удален успешно!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }

        // Метод для прямого удаления из базы данных
        private void DeleteUserDirectly(int userId)
        {
            try
            {
                string connectionString = usersTableAdapter.Connection.ConnectionString;
                string deleteQuery = "DELETE FROM users WHERE id = @id";

                using (var connection = new SqlConnection(connectionString))
                using (var command = new SqlCommand(deleteQuery, connection))
                {
                    command.Parameters.AddWithValue("@id", userId);
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        // Обновляем данные после удаления
                        this.usersTableAdapter.Fill(this.dataSet5.users);
                    }
                    else
                    {
                        MessageBox.Show("Запись не была найдена в базе данных.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при прямом удалении: {ex.Message}");
                throw;
            }
        }

        // ГЛАВНЫЙ МЕТОД СОХРАНЕНИЯ ДАННЫХ
        private void SaveData()
        {
            try
            {
                // 1. Завершаем редактирование текущей ячейки в DataGridView
                usersDataGridView.EndEdit();

                // 2. Завершаем редактирование в BindingSource
                usersBindingSource.EndEdit();

                // 3. Проверяем валидацию
                this.Validate();

                // 4. Проверяем, есть ли изменения для сохранения
                if (dataSet5.users.GetChanges() != null)
                {
                    // 5. Сохраняем изменения в базу данных
                    int rowsAffected = usersTableAdapter.Update(dataSet5.users);

                    MessageBox.Show($"Данные успешно сохранены! Обновлено записей: {rowsAffected}");
                }
                else
                {
                    MessageBox.Show("Нет изменений для сохранения.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        // Автоматическое завершение редактирования при переходе на другую строку
        private void dataGridView1_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            usersDataGridView.EndEdit();
        }

        // Автоматическое завершение редактирования при изменении ячейки
        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                // Помечаем, что есть изменения
                dataSet5.users.GetChanges();
            }
        }
    }
}