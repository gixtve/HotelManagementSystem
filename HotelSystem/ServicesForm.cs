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
    public partial class ServicesForm : Form
    {
        private DataTable _servicesTable;
        private DataTable _corpsTable;
        private int _selectedServiceId = 0;
        public ServicesForm()
        {
            InitializeComponent();
            this.btnClose.Click += btnClose_Click;
            this.btnSave.Click += btnSave_Click;
            this.btnRefresh.Click += btnRefresh_Click;
            this.btnDelete.Click += btnDelete_Click;
            this.dgvServices.SelectionChanged += dgvServices_SelectionChanged;
            LoadData();
        }

        private void LoadData()
        {
            
            string corpsSql = "SELECT ID_корпуса, Название FROM Корпус ORDER BY Название";
            _corpsTable = DB.GetTable(corpsSql);

            
            clbCorps.Items.Clear();
            foreach (DataRow row in _corpsTable.Rows)
            {
                string corpName = row["Название"].ToString();
                int corpId = Convert.ToInt32(row["ID_корпуса"]);
                clbCorps.Items.Add(corpName, false);
                
                clbCorps.Items[clbCorps.Items.Count - 1] = corpName + "|" + corpId;
            }

            string sql = @"
                SELECT 
                    У.ID_услуги,
                    У.Название AS [Название],
                    У.Цена,
                    STRING_AGG(К.Название, ', ') AS [Доступна в корпусах]
                FROM Услуга У
                LEFT JOIN Услуги_корпуса УК ON У.ID_услуги = УК.ID_услуги
                LEFT JOIN Корпус К ON УК.ID_корпуса = К.ID_корпуса
                GROUP BY У.ID_услуги, У.Название, У.Цена
                ORDER BY У.Название";

            _servicesTable = DB.GetTable(sql);

            dgvServices.Columns.Clear();

            
            DataGridViewTextBoxColumn idColumn = new DataGridViewTextBoxColumn();
            idColumn.Name = "ID_услуги";
            idColumn.HeaderText = "ID";
            idColumn.DataPropertyName = "ID_услуги";
            idColumn.ReadOnly = true;

           
            DataGridViewTextBoxColumn nameColumn = new DataGridViewTextBoxColumn();
            nameColumn.Name = "Название";
            nameColumn.HeaderText = "Название";
            nameColumn.DataPropertyName = "Название";

            
            DataGridViewTextBoxColumn priceColumn = new DataGridViewTextBoxColumn();
            priceColumn.Name = "Цена";
            priceColumn.HeaderText = "Цена";
            priceColumn.DataPropertyName = "Цена";

            
            DataGridViewTextBoxColumn corpsColumn = new DataGridViewTextBoxColumn();
            corpsColumn.Name = "Доступна в корпусах";
            corpsColumn.HeaderText = "Доступна в корпусах";
            corpsColumn.DataPropertyName = "Доступна в корпусах";
            corpsColumn.ReadOnly = true;

            dgvServices.Columns.Add(idColumn);
            dgvServices.Columns.Add(nameColumn);
            dgvServices.Columns.Add(priceColumn);
            dgvServices.Columns.Add(corpsColumn);

            dgvServices.DataSource = _servicesTable;

            dgvServices.AllowUserToAddRows = true;
            dgvServices.AllowUserToDeleteRows = false;
            dgvServices.ReadOnly = false;
            dgvServices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvServices.Columns["ID_услуги"].Visible = false;
        }

        
        private void dgvServices_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvServices.SelectedRows.Count == 0)
            {
                clbCorps.ClearSelected();
                return;
            }

            DataGridViewRow row = dgvServices.SelectedRows[0];
            _selectedServiceId = Convert.ToInt32(row.Cells["ID_услуги"].Value);

            
            string sql = "SELECT ID_корпуса FROM Услуги_корпуса WHERE ID_услуги = @id";
            SqlParameter[] pars = { new SqlParameter("@id", _selectedServiceId) };
            DataTable dt = DB.GetTable(sql, pars);

            List<int> selectedCorps = new List<int>();
            foreach (DataRow r in dt.Rows)
            {
                selectedCorps.Add(Convert.ToInt32(r["ID_корпуса"]));
            }

            
            for (int i = 0; i < clbCorps.Items.Count; i++)
            {
                string item = clbCorps.Items[i].ToString();
                string[] parts = item.Split('|');
                if (parts.Length == 2)
                {
                    int corpId = Convert.ToInt32(parts[1]);
                    clbCorps.SetItemChecked(i, selectedCorps.Contains(corpId));
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                dgvServices.EndEdit();

                
                foreach (DataRow row in _servicesTable.Rows)
                {
                    if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Detached)
                        continue;

                    int serviceId = 0;
                    if (row["ID_услуги"] != DBNull.Value)
                        serviceId = Convert.ToInt32(row["ID_услуги"]);

                    string name = row["Название"]?.ToString() ?? "";
                    decimal price = 0;
                    if (row["Цена"] != DBNull.Value)
                        price = Convert.ToDecimal(row["Цена"]);

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        MessageBox.Show("Название услуги не может быть пустым!");
                        return;
                    }

                    if (price < 0)
                    {
                        MessageBox.Show("Цена должна быть положительным числом!");
                        return;
                    }

                    
                    if (serviceId > 0)
                    {
                        string checkSql = @"
                    SELECT COUNT(*) FROM Услуга 
                    WHERE Название = @name AND ID_услуги != @id";

                        SqlParameter[] checkPars = {
                    new SqlParameter("@name", name),
                    new SqlParameter("@id", serviceId)
                };

                        int exists = Convert.ToInt32(DB.GetScalar(checkSql, checkPars));
                        if (exists > 0)
                        {
                            MessageBox.Show($"Услуга '{name}' уже существует!");
                            return;
                        }
                    }

                    if (serviceId == 0) 
                    {
                        string insertSql = @"
                    INSERT INTO Услуга (Название, Цена)
                    VALUES (@name, @price);
                    SELECT SCOPE_IDENTITY();";

                        object newId = DB.GetScalar(insertSql, new SqlParameter[] {
                    new SqlParameter("@name", name),
                    new SqlParameter("@price", price)
                });

                        if (newId != null)
                        {
                            int newServiceId = Convert.ToInt32(newId);
                            row["ID_услуги"] = newServiceId; 

                            
                            if (_selectedServiceId == 0)
                            {
                                _selectedServiceId = newServiceId;
                            }
                        }
                    }
                    else 
                    {
                        string updateSql = @"
                    UPDATE Услуга 
                    SET Название = @name, 
                        Цена = @price
                    WHERE ID_услуги = @id";

                        DB.Execute(updateSql, new SqlParameter[] {
                    new SqlParameter("@name", name),
                    new SqlParameter("@price", price),
                    new SqlParameter("@id", serviceId)
                });
                    }
                }

                
                if (_selectedServiceId > 0)
                {
                    
                    string checkServiceSql = "SELECT COUNT(*) FROM Услуга WHERE ID_услуги = @id";
                    SqlParameter[] checkServicePars = { new SqlParameter("@id", _selectedServiceId) };
                    int serviceExists = Convert.ToInt32(DB.GetScalar(checkServiceSql, checkServicePars));

                    if (serviceExists > 0)
                    {
                       
                        string deleteSql = "DELETE FROM Услуги_корпуса WHERE ID_услуги = @id";
                        DB.Execute(deleteSql, new SqlParameter[] { new SqlParameter("@id", _selectedServiceId) });

                        
                        for (int i = 0; i < clbCorps.Items.Count; i++)
                        {
                            if (clbCorps.GetItemChecked(i))
                            {
                                string item = clbCorps.Items[i].ToString();
                                string[] parts = item.Split('|');
                                if (parts.Length == 2)
                                {
                                    int corpId = Convert.ToInt32(parts[1]);
                                    string insertSql = @"
                                INSERT INTO Услуги_корпуса (ID_корпуса, ID_услуги)
                                VALUES (@corpId, @serviceId)";

                                    DB.Execute(insertSql, new SqlParameter[] {
                                new SqlParameter("@corpId", corpId),
                                new SqlParameter("@serviceId", _selectedServiceId)
                            });
                                }
                            }
                        }
                    }
                }

                LoadData();
                MessageBox.Show("✅ Изменения успешно сохранены!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvServices.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите услугу для удаления!");
                return;
            }

            DataGridViewRow row = dgvServices.SelectedRows[0];
            int serviceId = Convert.ToInt32(row.Cells["ID_услуги"].Value);
            string serviceName = row.Cells["Название"].Value.ToString();

            
            string checkSql = "SELECT COUNT(*) FROM Услуги_корпуса WHERE ID_услуги = @id";
            SqlParameter[] checkPars = { new SqlParameter("@id", serviceId) };
            int count = Convert.ToInt32(DB.GetScalar(checkSql, checkPars));

            if (count > 0)
            {
                DialogResult result = MessageBox.Show(
                    $"Услуга '{serviceName}' привязана к {count} корпус(ам).\nУдалить вместе с привязками?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    
                    string deleteLinksSql = "DELETE FROM Услуги_корпуса WHERE ID_услуги = @id";
                    DB.Execute(deleteLinksSql, new SqlParameter[] { new SqlParameter("@id", serviceId) });

                   
                    string deleteSql = "DELETE FROM Услуга WHERE ID_услуги = @id";
                    DB.Execute(deleteSql, new SqlParameter[] { new SqlParameter("@id", serviceId) });

                    LoadData();
                    MessageBox.Show($"Услуга '{serviceName}' и её привязки удалены!", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            
            string checkSql2 = "SELECT COUNT(*) FROM Оказанная_услуга WHERE ID_услуги = @id";
            SqlParameter[] checkPars2 = { new SqlParameter("@id", serviceId) };
            int count2 = Convert.ToInt32(DB.GetScalar(checkSql2, checkPars2));

            if (count2 > 0)
            {
                MessageBox.Show($"Невозможно удалить услугу '{serviceName}'!\nОна уже была оказана {count2} раз(а).");
                return;
            }

            DialogResult result2 = MessageBox.Show(
                $"Вы уверены, что хотите удалить услугу '{serviceName}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result2 == DialogResult.Yes)
            {
                string deleteSql = "DELETE FROM Услуга WHERE ID_услуги = @id";
                DB.Execute(deleteSql, new SqlParameter[] { new SqlParameter("@id", serviceId) });

                LoadData();
                MessageBox.Show($"Услуга '{serviceName}' успешно удалена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
            MessageBox.Show("Данные обновлены!", "Информация",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
