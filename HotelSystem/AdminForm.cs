using Microsoft.Reporting.WinForms;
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

namespace HotelSystem
{
    public partial class AdminForm : Form
    {
        private Form1 _mainForm;

        
        public AdminForm(Form1 mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;

            reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            reportViewer1.Dock = DockStyle.Fill;
            
            reportViewer1.Name = "reportViewer1";
            
            reportViewer1.TabIndex = 0;

            reportViewer1.Location = new System.Drawing.Point(0, 100);
            reportViewer1.Size = new System.Drawing.Size(this.tabPage2.Width, this.tabPage2.Height - 100);
            reportViewer1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            
            this.tabPage2.Controls.Add(reportViewer1);

            this.btnCorps.Click += btnCorps_Click;
            this.btnCategories.Click += btnCategories_Click;
            this.btnRooms.Click += btnRooms_Click;
            this.btnServices.Click += btnServices_Click;
            this.btnEmployees.Click += btnEmployees_Click;
            this.btnOccupancy.Click += btnOccupancy_Click;
            this.btnPopularity.Click += btnPopularity_Click;
            this.btnIncome.Click += btnIncome_Click;
            this.btnConfirmBooking.Click += btnConfirmBooking_Click;
            this.btnLogout.Click += btnLogout_Click;
            this.FormClosing += AdminForm_FormClosing;

            LoadPendingBookings();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            
            this.Close();

            
            if (_mainForm != null)
            {
                _mainForm.Show();
                _mainForm.ClearFields();  
            }
        }

        
        private void AdminForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            if (_mainForm != null && !_mainForm.Visible)
            {
                _mainForm.Show();
                _mainForm.ClearFields();
            }
        }
        
        private void LoadPendingBookings()
        {
            string sql = @"
        SELECT 
            Б.ID_бронирования,
            Кл.Фамилия + ' ' + Кл.Имя AS Клиент,
            Н.Номер_комнаты AS Номер,
            К.Название AS Корпус,
            FORMAT(Б.Дата_заезда, 'dd.MM.yyyy HH:mm') AS [Дата заезда],
            FORMAT(Б.Дата_выезда, 'dd.MM.yyyy HH:mm') AS [Дата выезда],
            FORMAT(Б.Дата_бронирования, 'dd.MM.yyyy HH:mm') AS [Дата бронирования]
        FROM Бронирование Б
        JOIN Номер Н ON Б.ID_номера = Н.ID_номера
        JOIN Корпус К ON Н.ID_корпуса = К.ID_корпуса
        JOIN Клиент Кл ON Б.ID_клиента = Кл.ID_клиента
        WHERE NOT EXISTS (
            SELECT 1 FROM Подтвержденные_брони 
            WHERE ID_бронирования = Б.ID_бронирования
        )
        AND NOT EXISTS (
            SELECT 1 FROM Отмена 
            WHERE ID_бронирования = Б.ID_бронирования
        )
        AND Б.Дата_выезда >= CAST(GETDATE() AS DATE)
        ORDER BY Б.Дата_заезда";

            dgvPending.DataSource = DB.GetTable(sql);

            if (dgvPending.Columns["ID_бронирования"] != null)
                dgvPending.Columns["ID_бронирования"].Visible = false;
        }

        
        private void btnConfirmBooking_Click(object sender, EventArgs e)
        {
            if (dgvPending.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите бронь для подтверждения!");
                return;
            }

            DataGridViewRow row = dgvPending.SelectedRows[0];
            int bookingId = Convert.ToInt32(row.Cells["ID_бронирования"].Value);
            string clientName = row.Cells["Клиент"].Value.ToString();
            string roomNumber = row.Cells["Номер"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"Подтвердить бронь для {clientName} на номер {roomNumber}?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string sql = @"
            INSERT INTO Подтвержденные_брони (ID_бронирования, Дата_подтверждения)
            VALUES (@id, GETDATE())";

                DB.Execute(sql, new SqlParameter[] {
            new SqlParameter("@id", bookingId)
        });

                MessageBox.Show($"Бронь для {clientName} подтверждена!");
                LoadPendingBookings();
            }
        }
        private void btnCorps_Click(object sender, EventArgs e)
        {
            CorpsForm form = new CorpsForm();
            form.ShowDialog();
        }
        private void btnCategories_Click(object sender, EventArgs e)
        {
            CategoriesForm form = new CategoriesForm();
            form.ShowDialog();
        }
        private void btnRooms_Click(object sender, EventArgs e)
        {
            RoomsForm form = new RoomsForm();
            form.ShowDialog();
        }
        private void btnServices_Click(object sender, EventArgs e)
        {
            ServicesForm form = new ServicesForm();
            form.ShowDialog();
        }
        private void btnEmployees_Click(object sender, EventArgs e)
        {
            EmployeesForm form = new EmployeesForm();
            form.ShowDialog();
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            
        }

        private void btnOccupancy_Click(object sender, EventArgs e)
        {
            string sql = @"
        SELECT 
            Корпус,
            [Всего номеров] AS Всего_номеров,
            Занято,
            Свободно,
            [Процент загрузки] AS Процент_загрузки
        FROM vw_ЗагрузкаНомеров";

            DataTable dt = DB.GetTable(sql);

            string reportPath = Application.StartupPath + @"\ReportOccupancy.rdlc";

            if (!System.IO.File.Exists(reportPath))
            {
                MessageBox.Show($"Файл отчета не найден: {reportPath}");
                return;
            }

            reportViewer1.LocalReport.ReportPath = reportPath;
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("ReportData", dt));
            reportViewer1.RefreshReport();
        }

        private void btnPopularity_Click(object sender, EventArgs e)
        {
            
             DataTable dt = DB.GetTable("SELECT Категория, [Количество бронирований] AS Количество_бронирований FROM vw_ПопулярностьКатегорий");

            string reportPath = Application.StartupPath + @"\ReportPopularity.rdlc";

            if (!System.IO.File.Exists(reportPath))
            {
                MessageBox.Show($"Файл отчета не найден: {reportPath}");
                return;
            }

            reportViewer1.LocalReport.ReportPath = reportPath;
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", dt));
            reportViewer1.RefreshReport();
        }

        private void btnIncome_Click(object sender, EventArgs e)
        {
            string sql = @"
        SELECT 
            Корпус,
            Доход_от_проживания,
            Доход_от_услуг,
            Итого
        FROM vw_ДоходыПоКорпусам";

            DataTable dt = DB.GetTable(sql);

            string reportPath = Application.StartupPath + @"\ReportIncome.rdlc";

            if (!System.IO.File.Exists(reportPath))
            {
                MessageBox.Show($"Файл отчета не найден: {reportPath}");
                return;
            }

            reportViewer1.LocalReport.ReportPath = reportPath;
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet2", dt));
            reportViewer1.RefreshReport();
        }
    }
}
