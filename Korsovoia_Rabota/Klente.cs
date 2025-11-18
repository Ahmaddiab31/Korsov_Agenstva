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
    public partial class Klente : Form
    {
        public Klente()
        {
            InitializeComponent();
            InitializeDataComponents();
            CheckAuthorization();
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

        private void InitializeDataComponents()
        {
            try
            {
                if (dataSet51 == null)
                    dataSet51 = new DataSet5();

                if (klentTableAdapter1 == null)
                    klentTableAdapter1 = new DataSet5TableAdapters.KlentTableAdapter();

                if (klentBindingSource1 == null)
                {
                    klentBindingSource1 = new BindingSource();
                    klentBindingSource1.DataSource = dataSet51;
                    klentBindingSource1.DataMember = "Klent";
                }

                if (klentDataGridView.DataSource == null)
                    klentDataGridView.DataSource = klentBindingSource1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации компонентов: {ex.Message}");
            }
        }

        private void Klente_Load(object sender, EventArgs e)
        {
            try
            {
                this.klentTableAdapter1.Fill(this.dataSet51.Klent);

                if (dataSet51 == null || klentTableAdapter1 == null || klentBindingSource1 == null)
                {
                    InitializeDataComponents();
                }

                this.klentTableAdapter1.Fill(this.dataSet51.Klent);

                klentDataGridView.ReadOnly = false;
                klentDataGridView.AllowUserToAddRows = true;
                klentDataGridView.AllowUserToDeleteRows = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки формы: {ex.Message}");
            }
        }

        // КНОПКА СОХРАНИТЬ
        private void button2_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        // Кнопка Удалить
        private void button3_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (klentBindingSource1 == null || klentBindingSource1.Current == null)
                {
                    MessageBox.Show("Выберите запись для удаления.");
                    return;
                }

                DataRowView rowView = (DataRowView)klentBindingSource1.Current;
                string userName = rowView["Name"]?.ToString() ?? "неизвестно";

                DialogResult result = MessageBox.Show(
                    $"Удалить клиента: {userName}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    klentBindingSource1.RemoveCurrent();
                    SaveData();
                    MessageBox.Show("Клиент удален успешно!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }

        // КНОПКА ОТКРЫТЬ ДЛЯ РЕДАКТИРОВАНИЯ
        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверяем, что выбрана запись
                if (klentBindingSource1 == null || klentBindingSource1.Current == null)
                {
                    MessageBox.Show("Выберите запись для редактирования.");
                    return;
                }

                // Получаем выбранную запись
                DataRowView selectedRow = (DataRowView)klentBindingSource1.Current;

                // Получаем ID записи (или другой идентификатор)
                int recordId = Convert.ToInt32(selectedRow["id"]);

                // Создаем форму редактирования и передаем ID записи
                Klent_open editForm = new Klent_open(recordId, selectedRow);
                editForm.ShowDialog(); // ShowDialog для модального окна

                // Обновляем данные после закрытия окна редактирования
                this.klentTableAdapter1.Fill(this.dataSet51.Klent);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия записи: {ex.Message}");
            }
        }

        // Метод сохранения данных
        private void SaveData()
        {
            try
            {
                if (klentDataGridView == null || klentBindingSource1 == null || dataSet51 == null)
                {
                    MessageBox.Show("Компоненты данных не инициализированы.");
                    return;
                }

                klentDataGridView.EndEdit();
                klentBindingSource1.EndEdit();
                this.Validate();
                this.tableAdapterManager1.UpdateAll(this.dataSet51);

                MessageBox.Show("Данные успешно сохранены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Mainpage mainpage = new Mainpage();
            mainpage.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add_Klente add_Klente = new Add_Klente();
            add_Klente.Show();
            this.Close();
        }
    }
}