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
    public partial class CategoriesForm : Form
    {
        private DataTable _categoriesTable;

        public CategoriesForm()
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
            string sql = @"
                SELECT 
                    ID_категории,
                    Название AS [Название],
                    Вместимость,
                    Базовая_цена AS [Цена за сутки]
                FROM Категория_номера
                ORDER BY Название";

            _categoriesTable = DB.GetTable(sql);

            dgvCategories.Columns.Clear();

            DataGridViewTextBoxColumn idColumn = new DataGridViewTextBoxColumn();
            idColumn.Name = "ID_категории";
            idColumn.HeaderText = "ID";
            idColumn.DataPropertyName = "ID_категории";
            idColumn.ReadOnly = true;

            DataGridViewTextBoxColumn nameColumn = new DataGridViewTextBoxColumn();
            nameColumn.Name = "Название";
            nameColumn.HeaderText = "Название";
            nameColumn.DataPropertyName = "Название";

            DataGridViewTextBoxColumn capacityColumn = new DataGridViewTextBoxColumn();
            capacityColumn.Name = "Вместимость";
            capacityColumn.HeaderText = "Вместимость";
            capacityColumn.DataPropertyName = "Вместимость";

            DataGridViewTextBoxColumn priceColumn = new DataGridViewTextBoxColumn();
            priceColumn.Name = "Цена за сутки";
            priceColumn.HeaderText = "Цена за сутки";
            priceColumn.DataPropertyName = "Цена за сутки";

            dgvCategories.Columns.Add(idColumn);
            dgvCategories.Columns.Add(nameColumn);
            dgvCategories.Columns.Add(capacityColumn);
            dgvCategories.Columns.Add(priceColumn);

            dgvCategories.DataSource = _categoriesTable;

            dgvCategories.Columns["ID_категории"].Visible = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                dgvCategories.EndEdit();

                foreach (DataRow row in _categoriesTable.Rows)
                {
                    if (row.RowState == DataRowState.Deleted || row.RowState == DataRowState.Detached)
                        continue;

                    int categoryId = 0;
                    if (row["ID_категории"] != DBNull.Value)
                        categoryId = Convert.ToInt32(row["ID_категории"]);

                    string name = row["Название"]?.ToString() ?? "";
                    int capacity = 0;
                    if (row["Вместимость"] != DBNull.Value)
                        capacity = Convert.ToInt32(row["Вместимость"]);
                    decimal price = 0;
                    if (row["Цена за сутки"] != DBNull.Value)
                        price = Convert.ToDecimal(row["Цена за сутки"]);

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        MessageBox.Show("Название категории не может быть пустым!");
                        return;
                    }

                    if (capacity <= 0)
                    {
                        MessageBox.Show("Вместимость должна быть положительным числом!");
                        return;
                    }

                    if (price < 0)
                    {
                        MessageBox.Show("Цена должна быть положительным числом!");
                        return;
                    }

                    
                    string checkSql = @"
                        SELECT COUNT(*) FROM Категория_номера 
                        WHERE Название = @name AND ID_категории != @id";

                    SqlParameter[] checkPars = {
                        new SqlParameter("@name", name),
                        new SqlParameter("@id", categoryId)
                    };

                    int exists = Convert.ToInt32(DB.GetScalar(checkSql, checkPars));
                    if (exists > 0)
                    {
                        MessageBox.Show($"Категория '{name}' уже существует!");
                        return;
                    }

                    if (categoryId == 0)
                    {
                        string insertSql = @"
                            INSERT INTO Категория_номера (Название, Вместимость, Базовая_цена)
                            VALUES (@name, @capacity, @price)";

                        DB.Execute(insertSql, new SqlParameter[] {
                            new SqlParameter("@name", name),
                            new SqlParameter("@capacity", capacity),
                            new SqlParameter("@price", price)
                        });
                    }
                    else
                    {
                        string updateSql = @"
                            UPDATE Категория_номера 
                            SET Название = @name, 
                                Вместимость = @capacity, 
                                Базовая_цена = @price
                            WHERE ID_категории = @id";

                        DB.Execute(updateSql, new SqlParameter[] {
                            new SqlParameter("@name", name),
                            new SqlParameter("@capacity", capacity),
                            new SqlParameter("@price", price),
                            new SqlParameter("@id", categoryId)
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
            if (dgvCategories.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите категорию для удаления!");
                return;
            }

            DataGridViewRow row = dgvCategories.SelectedRows[0];
            int categoryId = Convert.ToInt32(row.Cells["ID_категории"].Value);
            string categoryName = row.Cells["Название"].Value.ToString();

         
            string checkSql = "SELECT COUNT(*) FROM Номер WHERE ID_категории = @id";
            SqlParameter[] checkPars = { new SqlParameter("@id", categoryId) };
            int count = Convert.ToInt32(DB.GetScalar(checkSql, checkPars));

            if (count > 0)
            {
                MessageBox.Show($"Невозможно удалить категорию '{categoryName}'!\nУ нее есть {count} номер(ов).");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить категорию '{categoryName}'?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string deleteSql = "DELETE FROM Категория_номера WHERE ID_категории = @id";
                DB.Execute(deleteSql, new SqlParameter[] { new SqlParameter("@id", categoryId) });

                LoadData();
                MessageBox.Show($"Категория '{categoryName}' успешно удалена!", "Успех",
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
