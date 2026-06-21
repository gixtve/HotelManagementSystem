using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace HotelSystem
{
    public partial class AddServiceForm : Form
    {
        private int _bookingId;
        private string _clientName;
        private string _roomNumber;
        private int _corpId;
        private DataTable _servicesForCombo;

        public AddServiceForm(int bookingId, string clientName, string roomNumber, int corpId)
        {
            InitializeComponent();
            _bookingId = bookingId;
            _clientName = clientName;
            _roomNumber = roomNumber;
            _corpId = corpId;

            lblClient.Text = $"Клиент: {_clientName}";
            lblRoom.Text = $"Номер: {_roomNumber}";

            this.btnDelete.Click += btnDelete_Click;
            this.btnSave.Click += btnSave_Click;
            this.btnRefresh.Click += btnRefresh_Click;
            this.btnClose.Click += btnClose_Click;
            dgvServices.DataBindingComplete += (s, e) => {
                
            };

            LoadServicesForCombo();
            LoadAddedServices();
        }

        private void LoadServicesForCombo()
        {
            string sql = @"
                SELECT 
                    У.ID_услуги,
                    У.Название + ' (' + CAST(У.Цена AS NVARCHAR) + ' руб.)' AS Название_с_ценой
                FROM Услуга У
                JOIN Услуги_корпуса УК ON У.ID_услуги = УК.ID_услуги
                WHERE УК.ID_корпуса = @corpId
                ORDER BY У.Название";

            SqlParameter[] pars = {
                new SqlParameter("@corpId", _corpId)
            };

            _servicesForCombo = DB.GetTable(sql, pars);
        }

        private void LoadAddedServices()
        {
            string sql = @"
                SELECT 
                    ОУ.ID_оказания,
                    У.ID_услуги,
                    У.Название + ' (' + CAST(У.Цена AS NVARCHAR) + ' руб.)' AS Название_с_ценой
                FROM Оказанная_услуга ОУ
                JOIN Услуга У ON ОУ.ID_услуги = У.ID_услуги
                WHERE ОУ.ID_бронирования = @bookingId
                ORDER BY У.Название";

            SqlParameter[] pars = {
                new SqlParameter("@bookingId", _bookingId)
            };

            DataTable addedServices = DB.GetTable(sql, pars);

            dgvServices.Columns.Clear();

            
            DataGridViewTextBoxColumn idColumn = new DataGridViewTextBoxColumn();
            idColumn.Name = "ID_оказания";
            idColumn.HeaderText = "ID";
            idColumn.Visible = false;

           
            DataGridViewTextBoxColumn serviceIdColumn = new DataGridViewTextBoxColumn();
            serviceIdColumn.Name = "ID_услуги";
            serviceIdColumn.HeaderText = "ID_услуги";
            serviceIdColumn.Visible = false;

            
            DataGridViewComboBoxColumn comboColumn = new DataGridViewComboBoxColumn();
            comboColumn.Name = "Услуга";
            comboColumn.HeaderText = "Услуга";
            comboColumn.DataSource = _servicesForCombo;
            comboColumn.DisplayMember = "Название_с_ценой";
            comboColumn.ValueMember = "ID_услуги";
            comboColumn.DataPropertyName = "ID_услуги";
            comboColumn.Width = 300;

            dgvServices.Columns.Add(idColumn);
            dgvServices.Columns.Add(serviceIdColumn);
            dgvServices.Columns.Add(comboColumn);

            
            dgvServices.Rows.Clear();
            foreach (DataRow row in addedServices.Rows)
            {
                int rowIndex = dgvServices.Rows.Add();
                dgvServices.Rows[rowIndex].Cells["ID_оказания"].Value = row["ID_оказания"];
                dgvServices.Rows[rowIndex].Cells["ID_услуги"].Value = row["ID_услуги"];
                dgvServices.Rows[rowIndex].Cells["Услуга"].Value = row["ID_услуги"];
            }

            dgvServices.AllowUserToAddRows = true;
            dgvServices.AllowUserToDeleteRows = false;
            dgvServices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvServices.EditingControlShowing += dgvServices_EditingControlShowing;

            UpdateTotal();
        }

        private void dgvServices_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvServices.CurrentCell.ColumnIndex == dgvServices.Columns["Услуга"].Index)
            {
                ComboBox combo = e.Control as ComboBox;
                if (combo != null)
                {
                   
                    combo.SelectedIndexChanged -= Combo_SelectedIndexChanged;
                    
                    combo.SelectedIndexChanged += Combo_SelectedIndexChanged;
                }
            }
        }

        private void Combo_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox combo = sender as ComboBox;
            if (combo != null)
            {
                int rowIndex = dgvServices.CurrentCell.RowIndex;

                
                object value = combo.SelectedValue;
                if (value != null)
                {
                    try
                    {
                        int serviceId = Convert.ToInt32(value);
                        dgvServices.Rows[rowIndex].Cells["ID_услуги"].Value = serviceId;
                    }
                    catch
                    {
                        
                        if (value is DataRowView)
                        {
                            DataRowView drv = (DataRowView)value;
                            int serviceId = Convert.ToInt32(drv["ID_услуги"]);
                            dgvServices.Rows[rowIndex].Cells["ID_услуги"].Value = serviceId;
                        }
                    }
                    UpdateTotal();
                }
            }
        }

        private void UpdateTotal()
        {
            string sql = @"
                SELECT ISNULL(SUM(У.Цена), 0) 
                FROM Оказанная_услуга ОУ
                JOIN Услуга У ON ОУ.ID_услуги = У.ID_услуги
                WHERE ОУ.ID_бронирования = @bookingId";

            SqlParameter[] pars = {
                new SqlParameter("@bookingId", _bookingId)
            };

            object result = DB.GetScalar(sql, pars);
            decimal total = result != DBNull.Value ? Convert.ToDecimal(result) : 0;

            lblTotal.Text = $"Итого: {total:F2} руб.";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvServices.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите услугу для удаления!", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dgvServices.SelectedRows[0];
            int idOказания = Convert.ToInt32(row.Cells["ID_оказания"].Value);
            int serviceId = Convert.ToInt32(row.Cells["ID_услуги"].Value);

           
            string serviceName = "услугу";
            foreach (DataRow dr in _servicesForCombo.Rows)
            {
                if (Convert.ToInt32(dr["ID_услуги"]) == serviceId)
                {
                    serviceName = dr["Название_с_ценой"].ToString();
                    break;
                }
            }

            if (idOказания > 0)
            {
                DialogResult result = MessageBox.Show(
                    $"Удалить услугу '{serviceName}'?",
                    "Подтверждение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string deleteSql = "DELETE FROM Оказанная_услуга WHERE ID_оказания = @id";
                    DB.Execute(deleteSql, new SqlParameter[] {
                new SqlParameter("@id", idOказания)
            });

                    dgvServices.Rows.RemoveAt(row.Index);
                    UpdateTotal();
                }
            }
            else
            {
                dgvServices.Rows.RemoveAt(row.Index);
                UpdateTotal();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                dgvServices.EndEdit();

                int addedCount = 0;
                foreach (DataGridViewRow row in dgvServices.Rows)
                {
                    if (row.IsNewRow) continue;

                    int serviceId = 0;
                    if (row.Cells["ID_услуги"].Value != null && row.Cells["ID_услуги"].Value != DBNull.Value)
                    {
                        serviceId = Convert.ToInt32(row.Cells["ID_услуги"].Value);
                    }

                    int idOказания = 0;
                    if (row.Cells["ID_оказания"].Value != null && row.Cells["ID_оказания"].Value != DBNull.Value)
                    {
                        idOказания = Convert.ToInt32(row.Cells["ID_оказания"].Value);
                    }

                    if (serviceId == 0) continue;

                    if (idOказания == 0)
                    {
                        string insertSql = @"
                    INSERT INTO Оказанная_услуга (ID_услуги, ID_корпуса, ID_бронирования)
                    VALUES (@serviceId, @corpId, @bookingId)";

                        DB.Execute(insertSql, new SqlParameter[] {
                    new SqlParameter("@serviceId", serviceId),
                    new SqlParameter("@corpId", _corpId),
                    new SqlParameter("@bookingId", _bookingId)
                });
                        addedCount++;
                    }
                }

                MessageBox.Show($"Успешно сохранено! Добавлено: {addedCount} услуг.",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadAddedServices();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAddedServices();
            MessageBox.Show("Данные обновлены!", "Обновление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {

            this.Close();
        }
    }
}


