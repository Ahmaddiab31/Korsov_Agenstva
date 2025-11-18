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
    public partial class Mainpage : Form
    {
        public Mainpage()
        {
            InitializeComponent();
            CheckAuthorization();
            ConfigureButtonsByRole();
            DisplayLoginInTextBox();
        }

        // Проверяем авторизацию при загрузке формы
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

        private void DisplayLoginInTextBox()
        {
            textBox1.Text = UserSession.Login;
        }

        private void ConfigureButtonsByRole()
        {
            // Скрываем кнопку "Сотрудники" для оператора
            if (UserSession.IsOperator())
            {
                button3.Visible = false;

                // Перемещаем кнопку "Клиенты" на место кнопки "Сотрудники" для красивого отображения
                button1.Location = new Point(340, 159);
                button4.Location = new Point(340, 350);
            }
            else
            {
                button3.Visible = true;
            }

            // Устанавливаем заголовок формы
            this.Text = $"Главная страница - {UserSession.Role}";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Klente klente = new Klente();
            klente.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Проверяем доступ перед открытием формы сотрудников
            if (!UserSession.HasAccessToEmployees())
            {
                MessageBox.Show("У вас нет доступа к управлению сотрудниками!", "Доступ запрещен",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            sotrydneke sotry = new sotrydneke();
            sotry.Show();
            this.Close();
        }

        // Кнопка выхода из системы
        private void buttonLogout_Click(object sender, EventArgs e)
        {
            UserSession.Logout();
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Close();
        }

        // При закрытии формы предлагаем выход
        private void Mainpage_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                DialogResult result = MessageBox.Show("Вы уверены, что хотите выйти?", "Подтверждение",
                                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    UserSession.Logout();
                }
                else
                {
                    e.Cancel = true;
                }
            }
        }
    }
}