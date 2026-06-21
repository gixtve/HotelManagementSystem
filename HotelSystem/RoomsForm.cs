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
    public partial class RoomsForm : Form
    {
        private DataTable _corpsTable;
        private DataTable _categoriesTable;
        private DataTable _roomsTable;
        public RoomsForm()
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
           
            string corpsSql = "SELECT ID_корпуса, Название, Этажность FROM Корпус ORDER BY Название";
            _corpsTable = DB.GetTable(corpsSql);

            
            string categoriesSql = "SELECT ID_категории, Название FROM Категория_номера ORDER BY Название";
            _categoriesTable = DB.GetTable(categoriesSql);

           
            DataGridViewComboBoxColumn corpColumn = new DataGridViewComboBoxColumn();
            corpColumn.Name = "Корпус";
            corpColumn.HeaderText = "Корпус";
            corpColumn.DataPropertyName = "ID_корпуса";
            corpColumn.DataSource = _corpsTable;
            corpColumn.DisplayMember = "Название";
            corpColumn.ValueMember = "ID_корпуса";
            corpColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;

            
            DataGridViewComboBoxColumn categoryColumn = new DataGridViewComboBoxColumn();
            categoryColumn.Name = "Категория";
            categoryColumn.HeaderText = "Категория";
            categoryColumn.DataPropertyName = "ID_категории";
            categoryColumn.DataSource = _categoriesTable;
            categoryColumn.DisplayMember = "Название";
            categoryColumn.ValueMember = "ID_категории";
            categoryColumn.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;

            
            string roomsSql = @"
                SELECT 
                    Н.ID_номера,
                    Н.ID_корпуса,
                    Н.ID_категории,
                    Н.Номер_комнаты AS [Номер комнаты],
                    Н.Этаж
                FROM Номер Н
                ORDER BY Н.ID_корпуса, Н.Номер_комнаты";

            _roomsTable = DB.GetTable(roomsSql);

            dgvRooms.Columns.Clear();

            
            DataGridViewTextBoxColumn idColumn = new DataGridViewTextBoxColumn();
            idColumn.Name = "ID_номера";
            idColumn.HeaderText = "ID";
            idColumn.DataPropertyName = "ID_номера";
            idColumn.ReadOnly = true;

            
            DataGridViewTextBoxColumn numberColumn = new DataGridViewTextBoxColumn();
            numberColumn.Name = "Номер комнаты";
            numberColumn.HeaderText = "Номер комнаты";
            numberColumn.DataPropertyName = "Номер комнаты";

           
            DataGridViewTextBoxColumn floorColumn = new DataGridViewTextBoxColumn();
            floorColumn.Name = "Этаж";
            floorColumn.HeaderText = "Этаж";
            floorColumn.DataPropertyName = "Этаж";

            
            dgvRooms.Columns.Add(idColumn);
            dgvRooms.Columns.Add(numberColumn);
            dgvRooms.Columns.Add(floorColumn);
            dgvRooms.Columns.Add(corpColumn);
            dgvRooms.Columns.Add(categoryColumn);

            dgvRooms.DataSource = _roomsTable;

            dgvRooms.Columns["ID_номера"].Visible = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                dgvRooms.EndEdit();

                foreach (DataRow row in _roomsTable.Rows)
                {
                    if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Detached)
                        continue;

                    int roomId = 0;
                    if (row["ID_номера"] != DBNull.Value)
                        roomId = Convert.ToInt32(row["ID_номера"]);

                    string roomNumber = row["Номер комнаты"]?.ToString() ?? "";
                    int floor = 0;
                    if (row["Этаж"] != DBNull.Value)
                        floor = Convert.ToInt32(row["Этаж"]);
                    int corpId = 0;
                    if (row["ID_корпуса"] != DBNull.Value)
                        corpId = Convert.ToInt32(row["ID_корпуса"]);
                    int categoryId = 0;
                    if (row["ID_категории"] != DBNull.Value)
                        categoryId = Convert.ToInt32(row["ID_категории"]);

                    
                    if (string.IsNullOrWhiteSpace(roomNumber))
                    {
                        MessageBox.Show("Номер комнаты не может быть пустым!");
                        return;
                    }

                    if (floor <= 0)
                    {
                        MessageBox.Show("Этаж должен быть положительным числом!");
                        return;
                    }

                    if (corpId == 0)
                    {
                        MessageBox.Show("Выберите корпус!");
                        return;
                    }

                    if (categoryId == 0)
                    {
                        MessageBox.Show("Выберите категорию!");
                        return;
                    }

                   
                    string floorCheckSql = "SELECT Этажность FROM Корпус WHERE ID_корпуса = @corpId";
                    SqlParameter[] floorCheckPars = { new SqlParameter("@corpId", corpId) };
                    DataTable floorCheck = DB.GetTable(floorCheckSql, floorCheckPars);

                    if (floorCheck.Rows.Count > 0)
                    {
                        int maxFloor = Convert.ToInt32(floorCheck.Rows[0]["Этажность"]);
                        if (floor > maxFloor)
                        {
                            MessageBox.Show($"Ошибка: В выбранном корпусе только {maxFloor} этажей!\nВы пытаетесь создать номер на {floor} этаже.");
                            return;
                        }
                    }

                    
                    string checkSql = @"
                        SELECT COUNT(*) FROM Номер 
                        WHERE ID_корпуса = @corpId 
                          AND Номер_комнаты = @roomNumber 
                          AND ID_номера != @id";

                    SqlParameter[] checkPars = {
                        new SqlParameter("@corpId", corpId),
                        new SqlParameter("@roomNumber", roomNumber),
                        new SqlParameter("@id", roomId)
                    };

                    int exists = Convert.ToInt32(DB.GetScalar(checkSql, checkPars));
                    if (exists > 0)
                    {
                        MessageBox.Show($" Номер '{roomNumber}' уже существует в этом корпусе!");
                        return;
                    }

                    if (roomId == 0)
                    {
                        string insertSql = @"
                            INSERT INTO Номер (ID_корпуса, ID_категории, Номер_комнаты, Этаж)
                            VALUES (@corpId, @categoryId, @roomNumber, @floor)";

                        DB.Execute(insertSql, new SqlParameter[] {
                            new SqlParameter("@corpId", corpId),
                            new SqlParameter("@categoryId", categoryId),
                            new SqlParameter("@roomNumber", roomNumber),
                            new SqlParameter("@floor", floor)
                        });
                    }
                    else
                    {
                        string updateSql = @"
                            UPDATE Номер 
                            SET ID_корпуса = @corpId, 
                                ID_категории = @categoryId, 
                                Номер_комнаты = @roomNumber, 
                                Этаж = @floor
                            WHERE ID_номера = @id";

                        DB.Execute(updateSql, new SqlParameter[] {
                            new SqlParameter("@corpId", corpId),
                            new SqlParameter("@categoryId", categoryId),
                            new SqlParameter("@roomNumber", roomNumber),
                            new SqlParameter("@floor", floor),
                            new SqlParameter("@id", roomId)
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
            if (dgvRooms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите номер для удаления!");
                return;
            }

            DataGridViewRow row = dgvRooms.SelectedRows[0];
            int roomId = Convert.ToInt32(row.Cells["ID_номера"].Value);
            string roomNumber = row.Cells["Номер комнаты"].Value.ToString();

            
            string checkSql = "SELECT COUNT(*) FROM Бронирование WHERE ID_номера = @id";
            SqlParameter[] checkPars = { new SqlParameter("@id", roomId) };
            int count = Convert.ToInt32(DB.GetScalar(checkSql, checkPars));

            if (count > 0)
            {
                MessageBox.Show($"Невозможно удалить номер '{roomNumber}'!\nУ него есть {count} бронирований.");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить номер '{roomNumber}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string deleteSql = "DELETE FROM Номер WHERE ID_номера = @id";
                DB.Execute(deleteSql, new SqlParameter[] { new SqlParameter("@id", roomId) });

                LoadData();
                MessageBox.Show($"Номер '{roomNumber}' успешно удален!", "Успех",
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
