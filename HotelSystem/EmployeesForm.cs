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
    public partial class EmployeesForm : Form
    {
        private DataTable _employeesTable;
        private DataTable _rolesTable;
        private DataTable _corpsTable;
        public EmployeesForm()
        {
            InitializeComponent();
            this.btnClose.Click += btnClose_Click;
            this.btnSave.Click += btnSave_Click;
            this.btnRefresh.Click += btnRefresh_Click;
            this.btnDelete.Click += btnDelete_Click;
            LoadData();
        }


        private void LoadData()
        {
            string rolesSql = "SELECT ID_роли, Роль FROM Роли ORDER BY Роль";
            _rolesTable = DB.GetTable(rolesSql);

            string corpsSql = "SELECT ID_корпуса, Название FROM Корпус ORDER BY Название";
            _corpsTable = DB.GetTable(corpsSql);

            
            DataGridViewComboBoxColumn roleColumn = new DataGridViewComboBoxColumn();
            roleColumn.Name = "Роль";
            roleColumn.HeaderText = "Роль";
            roleColumn.DataPropertyName = "ID_роли";
            roleColumn.DataSource = _rolesTable;
            roleColumn.DisplayMember = "Роль";
            roleColumn.ValueMember = "ID_роли";
            roleColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;

           
            DataGridViewComboBoxColumn corpColumn = new DataGridViewComboBoxColumn();
            corpColumn.Name = "Корпус";
            corpColumn.HeaderText = "Корпус";
            corpColumn.DataPropertyName = "ID_корпуса";
            corpColumn.DataSource = _corpsTable;
            corpColumn.DisplayMember = "Название";
            corpColumn.ValueMember = "ID_корпуса";
            corpColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;

            
            string sql = @"
                SELECT 
                    С.ID_сотрудника,
                    С.ID_роли,
                    С.ID_корпуса,
                    С.Логин,
                    С.Фамилия,
                    С.Имя,
                    С.Отчество,
                    '' AS Пароль
                FROM Сотрудник С
                ORDER BY С.Фамилия, С.Имя";

            _employeesTable = DB.GetTable(sql);

            dgvEmployees.Columns.Clear();

            
            DataGridViewTextBoxColumn idColumn = new DataGridViewTextBoxColumn();
            idColumn.Name = "ID_сотрудника";
            idColumn.HeaderText = "ID";
            idColumn.DataPropertyName = "ID_сотрудника";
            idColumn.ReadOnly = true;

            
            DataGridViewTextBoxColumn loginColumn = new DataGridViewTextBoxColumn();
            loginColumn.Name = "Логин";
            loginColumn.HeaderText = "Логин";
            loginColumn.DataPropertyName = "Логин";

            
            DataGridViewTextBoxColumn surnameColumn = new DataGridViewTextBoxColumn();
            surnameColumn.Name = "Фамилия";
            surnameColumn.HeaderText = "Фамилия";
            surnameColumn.DataPropertyName = "Фамилия";

            
            DataGridViewTextBoxColumn nameColumn = new DataGridViewTextBoxColumn();
            nameColumn.Name = "Имя";
            nameColumn.HeaderText = "Имя";
            nameColumn.DataPropertyName = "Имя";

           
            DataGridViewTextBoxColumn patronymicColumn = new DataGridViewTextBoxColumn();
            patronymicColumn.Name = "Отчество";
            patronymicColumn.HeaderText = "Отчество";
            patronymicColumn.DataPropertyName = "Отчество";

            DataGridViewTextBoxColumn passwordColumn = new DataGridViewTextBoxColumn();
            passwordColumn.Name = "Пароль";
            passwordColumn.HeaderText = "Пароль (новый)";
            passwordColumn.DataPropertyName = "Пароль";
            passwordColumn.Visible = true;
            passwordColumn.ReadOnly = false;

           
            dgvEmployees.Columns.Add(idColumn);
            dgvEmployees.Columns.Add(loginColumn);
            dgvEmployees.Columns.Add(surnameColumn);
            dgvEmployees.Columns.Add(nameColumn);
            dgvEmployees.Columns.Add(patronymicColumn);
            dgvEmployees.Columns.Add(passwordColumn);
            dgvEmployees.Columns.Add(roleColumn);
            dgvEmployees.Columns.Add(corpColumn);

            dgvEmployees.DataSource = _employeesTable;

            
            dgvEmployees.Columns["ID_сотрудника"].Visible = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                dgvEmployees.EndEdit();

                foreach (DataRow row in _employeesTable.Rows)
                {
                    if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Detached)
                        continue;

                    int employeeId = 0;
                    if (row["ID_сотрудника"] != DBNull.Value)
                        employeeId = Convert.ToInt32(row["ID_сотрудника"]);

                    string login = row["Логин"]?.ToString() ?? "";
                    string surname = row["Фамилия"]?.ToString() ?? "";
                    string name = row["Имя"]?.ToString() ?? "";
                    string patronymic = row["Отчество"]?.ToString() ?? "";
                    string password = row["Пароль"]?.ToString() ?? "";
                    int roleId = 0;
                    if (row["ID_роли"] != DBNull.Value)
                        roleId = Convert.ToInt32(row["ID_роли"]);
                    int corpId = 0;
                    if (row["ID_корпуса"] != DBNull.Value)
                        corpId = Convert.ToInt32(row["ID_корпуса"]);

                    // Проверки
                    if (string.IsNullOrWhiteSpace(login))
                    {
                        MessageBox.Show("Логин не может быть пустым!");
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(surname))
                    {
                        MessageBox.Show("Фамилия не может быть пустой!");
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        MessageBox.Show("Имя не может быть пустым!");
                        return;
                    }

                    if (roleId == 0)
                    {
                        MessageBox.Show("Выберите роль!");
                        return;
                    }

                    if (corpId == 0)
                    {
                        MessageBox.Show("Выберите корпус!");
                        return;
                    }

                   
                    string checkSql = @"
                        SELECT COUNT(*) FROM Сотрудник 
                        WHERE Логин = @login AND ID_сотрудника != @id";

                    SqlParameter[] checkPars = {
                        new SqlParameter("@login", login),
                        new SqlParameter("@id", employeeId)
                    };

                    int exists = Convert.ToInt32(DB.GetScalar(checkSql, checkPars));
                    if (exists > 0)
                    {
                        MessageBox.Show($"Логин '{login}' уже используется!");
                        return;
                    }

                    if (employeeId == 0) 
                    {
                        if (string.IsNullOrWhiteSpace(password))
                        {
                            MessageBox.Show("Пароль не может быть пустым для нового сотрудника!");
                            return;
                        }

                        string insertSql = @"
                            INSERT INTO Сотрудник (ID_роли, ID_корпуса, Логин, Пароль, Фамилия, Имя, Отчество)
                            VALUES (@roleId, @corpId, @login, CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', @password), 2), @surname, @name, @patronymic)";

                        DB.Execute(insertSql, new SqlParameter[] {
                            new SqlParameter("@roleId", roleId),
                            new SqlParameter("@corpId", corpId),
                            new SqlParameter("@login", login),
                            new SqlParameter("@password", password),
                            new SqlParameter("@surname", surname),
                            new SqlParameter("@name", name),
                            new SqlParameter("@patronymic", string.IsNullOrWhiteSpace(patronymic) ? (object)DBNull.Value : patronymic)
                        });
                    }
                    else 
                    {
                       
                        if (!string.IsNullOrWhiteSpace(password))
                        {
                            string updateSql = @"
                                UPDATE Сотрудник 
                                SET ID_роли = @roleId, 
                                    ID_корпуса = @corpId, 
                                    Логин = @login, 
                                    Пароль = CONVERT(NVARCHAR(255), HASHBYTES('SHA2_256', @password), 2),
                                    Фамилия = @surname, 
                                    Имя = @name, 
                                    Отчество = @patronymic
                                WHERE ID_сотрудника = @id";

                            DB.Execute(updateSql, new SqlParameter[] {
                                new SqlParameter("@roleId", roleId),
                                new SqlParameter("@corpId", corpId),
                                new SqlParameter("@login", login),
                                new SqlParameter("@password", password),
                                new SqlParameter("@surname", surname),
                                new SqlParameter("@name", name),
                                new SqlParameter("@patronymic", string.IsNullOrWhiteSpace(patronymic) ? (object)DBNull.Value : patronymic),
                                new SqlParameter("@id", employeeId)
                            });
                        }
                        else
                        {
                            string updateSql = @"
                                UPDATE Сотрудник 
                                SET ID_роли = @roleId, 
                                    ID_корпуса = @corpId, 
                                    Логин = @login, 
                                    Фамилия = @surname, 
                                    Имя = @name, 
                                    Отчество = @patronymic
                                WHERE ID_сотрудника = @id";

                            DB.Execute(updateSql, new SqlParameter[] {
                                new SqlParameter("@roleId", roleId),
                                new SqlParameter("@corpId", corpId),
                                new SqlParameter("@login", login),
                                new SqlParameter("@surname", surname),
                                new SqlParameter("@name", name),
                                new SqlParameter("@patronymic", string.IsNullOrWhiteSpace(patronymic) ? (object)DBNull.Value : patronymic),
                                new SqlParameter("@id", employeeId)
                            });
                        }
                    }
                }

                LoadData();
                MessageBox.Show("Изменения успешно сохранены!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника для удаления!");
                return;
            }

            DataGridViewRow row = dgvEmployees.SelectedRows[0];
            int employeeId = Convert.ToInt32(row.Cells["ID_сотрудника"].Value);
            string fullName = row.Cells["Фамилия"].Value + " " + row.Cells["Имя"].Value;

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить сотрудника '{fullName}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string deleteSql = "DELETE FROM Сотрудник WHERE ID_сотрудника = @id";
                DB.Execute(deleteSql, new SqlParameter[] { new SqlParameter("@id", employeeId) });

                LoadData();
                MessageBox.Show($"Сотрудник '{fullName}' успешно удален!", "Успех",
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
