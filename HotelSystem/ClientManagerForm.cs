using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace HotelSystem
{
    public partial class ClientManagerForm : Form
    {
        public int SelectedClientId { get; set; }
        public ClientManagerForm()
        {
            InitializeComponent();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            
    string sql = @"SELECT * FROM Клиент 
                   WHERE Фамилия LIKE @val 
                   OR Имя LIKE @val 
                   OR Отчество LIKE @val 
                   OR Телефон LIKE @val";

            SqlParameter[] pars = {
        new SqlParameter("@val", "%" + txtSearch.Text + "%")
    };

            dgvClients.DataSource = DB.GetTable(sql, pars);
        }

        private void btnSelectExisting_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count > 0)
            {
                SelectedClientId = Convert.ToInt32(dgvClients.SelectedRows[0].Cells["ID_клиента"].Value);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnSaveClient_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtNewSurname.Text) ||
                string.IsNullOrWhiteSpace(txtNewName.Text) ||
                string.IsNullOrWhiteSpace(txtNewPhone.Text) ||
                string.IsNullOrWhiteSpace(txtNewPassport.Text))
            {
                MessageBox.Show("Ошибка: Фамилия, Имя, Телефон и Паспортные данные обязательны для заполнения!");
                return; 
            }

            string sql = @"INSERT INTO Клиент (Фамилия, Имя, Отчество, email, Телефон, Паспортные_данные) 
                   VALUES (@sn, @nm, @pt, @em, @ph, @pas); 
                   SELECT SCOPE_IDENTITY();";

            SqlParameter[] pars = {
        new SqlParameter("@sn", txtNewSurname.Text.Trim()),
        new SqlParameter("@nm", txtNewName.Text.Trim()),
        new SqlParameter("@pt", string.IsNullOrWhiteSpace(txtNewPatronymic.Text) ? (object)DBNull.Value : txtNewPatronymic.Text.Trim()),
        new SqlParameter("@em", string.IsNullOrWhiteSpace(txtNewEmail.Text) ? (object)DBNull.Value : txtNewEmail.Text.Trim()),
        new SqlParameter("@ph", txtNewPhone.Text.Trim()),
        new SqlParameter("@pas", txtNewPassport.Text.Trim())
    };

            try
            {
                using (SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-39O5O0A;Initial Catalog=ИСГК;Integrated Security=SSPI;"))
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddRange(pars);
                    conn.Open();
                    SelectedClientId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }
    }
    }

