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
    public partial class CorpsForm : Form
    {
        private DataTable _classesTable;
        private DataTable _corpsTable;

        public CorpsForm()
        {
            InitializeComponent();
            this.btnClose.Click += btnClose_Click;
            this.btnRefresh.Click += btnRefresh_Click;
            this.btnDelete.Click += btnDelete_Click; 
            LoadData();
        }

        private void LoadData()
        {
            string classesSql = "SELECT ID_класса, Название FROM Класс ORDER BY Название";
            _classesTable = DB.GetTable(classesSql);

            DataGridViewComboBoxColumn classColumn = new DataGridViewComboBoxColumn();
            classColumn.Name = "Класс";
            classColumn.HeaderText = "Класс";
            classColumn.DataPropertyName = "ID_класса";
            classColumn.DataSource = _classesTable;
            classColumn.DisplayMember = "Название";
            classColumn.ValueMember = "ID_класса";
            classColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;

            string corpsSql = @"
                SELECT 
                    К.ID_корпуса,
                    К.ID_класса,
                    К.Название AS [Название корпуса],
                    К.Этажность
                FROM Корпус К
                ORDER BY К.Название";

            _corpsTable = DB.GetTable(corpsSql);

            dgvCorps.Columns.Clear();

            DataGridViewTextBoxColumn idColumn = new DataGridViewTextBoxColumn();
            idColumn.Name = "ID_корпуса";
            idColumn.HeaderText = "ID";
            idColumn.DataPropertyName = "ID_корпуса";
            idColumn.ReadOnly = true;

            DataGridViewTextBoxColumn nameColumn = new DataGridViewTextBoxColumn();
            nameColumn.Name = "Название корпуса";
            nameColumn.HeaderText = "Название корпуса";
            nameColumn.DataPropertyName = "Название корпуса";

            DataGridViewTextBoxColumn floorsColumn = new DataGridViewTextBoxColumn();
            floorsColumn.Name = "Этажность";
            floorsColumn.HeaderText = "Этажность";
            floorsColumn.DataPropertyName = "Этажность";

            dgvCorps.Columns.Add(idColumn);
            dgvCorps.Columns.Add(nameColumn);
            dgvCorps.Columns.Add(floorsColumn);
            dgvCorps.Columns.Add(classColumn);

            dgvCorps.DataSource = _corpsTable;

            dgvCorps.Columns["ID_корпуса"].Visible = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                dgvCorps.EndEdit();

                foreach (DataRow row in _corpsTable.Rows)
                {
                    if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Detached)
                        continue;

                    int corpId = 0;
                    if (row["ID_корпуса"] != DBNull.Value)
                        corpId = Convert.ToInt32(row["ID_корпуса"]);

                    string name = row["Название корпуса"]?.ToString() ?? "";
                    int floors = 0;
                    if (row["Этажность"] != DBNull.Value)
                        floors = Convert.ToInt32(row["Этажность"]);
                    int classId = 0;
                    if (row["ID_класса"] != DBNull.Value)
                        classId = Convert.ToInt32(row["ID_класса"]);

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        MessageBox.Show("Название корпуса не может быть пустым!");
                        return;
                    }

                    if (floors <= 0)
                    {
                        MessageBox.Show("Этажность должна быть положительным числом!");
                        return;
                    }

                    if (classId == 0)
                    {
                        MessageBox.Show("Выберите класс!");
                        return;
                    }

                    if (corpId == 0)
                    {
                        string insertSql = @"
                            INSERT INTO Корпус (ID_класса, Название, Этажность)
                            VALUES (@classId, @name, @floors)";

                        DB.Execute(insertSql, new SqlParameter[] {
                            new SqlParameter("@classId", classId),
                            new SqlParameter("@name", name),
                            new SqlParameter("@floors", floors)
                        });
                    }
                    else
                    {
                        string updateSql = @"
                            UPDATE Корпус 
                            SET ID_класса = @classId, 
                                Название = @name, 
                                Этажность = @floors
                            WHERE ID_корпуса = @id";

                        DB.Execute(updateSql, new SqlParameter[] {
                            new SqlParameter("@classId", classId),
                            new SqlParameter("@name", name),
                            new SqlParameter("@floors", floors),
                            new SqlParameter("@id", corpId)
                        });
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
            if (dgvCorps.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите корпус для удаления!");
                return;
            }

            DataGridViewRow row = dgvCorps.SelectedRows[0];
            int corpId = Convert.ToInt32(row.Cells["ID_корпуса"].Value);
            string corpName = row.Cells["Название корпуса"].Value.ToString();

            string checkSql = "SELECT COUNT(*) FROM Номер WHERE ID_корпуса = @id";
            SqlParameter[] checkPars = { new SqlParameter("@id", corpId) };
            int count = Convert.ToInt32(DB.GetScalar(checkSql, checkPars));

            if (count > 0)
            {
                MessageBox.Show($"Невозможно удалить корпус '{corpName}'!\nВ нем есть {count} номер(ов).");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить корпус '{corpName}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string deleteSql = "DELETE FROM Корпус WHERE ID_корпуса = @id";
                DB.Execute(deleteSql, new SqlParameter[] { new SqlParameter("@id", corpId) });

                LoadData();
                MessageBox.Show($"Корпус '{corpName}' успешно удален!", "Успех",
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

