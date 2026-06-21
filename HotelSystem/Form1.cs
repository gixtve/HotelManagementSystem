using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace HotelSystem
{
    public partial class Form1 : Form
    {
        
        public int UserCorpId { get; private set; }
        public string UserRole { get; private set; }
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        public void ClearFields()
        {
            txtLogin.Text = "";
            txtPassword.Text = "";
            txtLogin.Focus();
        }
        private void btnEnter_Click(object sender, EventArgs e)
        {
           
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Заполни все поля!");
                return;
            }

            string sql = "EXEC sp_АвторизацияСотрудника @Логин, @Пароль";

            SqlParameter[] pars = {
                new SqlParameter("@Логин", txtLogin.Text),
                new SqlParameter("@Пароль", txtPassword.Text)
            };

            DataTable dt = DB.GetTable(sql, pars);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];

                
                this.UserRole = row["Роль"].ToString();
                this.UserCorpId = Convert.ToInt32(row["ID_корпуса"]);

                if (this.UserRole == "Администратор")
                {
                    AdminForm admin = new AdminForm(this);
                    this.Hide();
                    admin.Show();
                }
                else
                {
                    ReceptionForm reception = new ReceptionForm(this);
                    this.Hide();
                    reception.Show();
                }
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }
    }
}
