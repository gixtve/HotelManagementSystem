using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace HotelSystem
{
    public partial class CheckForm : Form
    {
        private int _bookingId;
        private string _clientName;
        private string _roomNumber;

        public CheckForm(int bookingId, string clientName, string roomNumber)
        {
            InitializeComponent();
            _bookingId = bookingId;
            _clientName = clientName;
            _roomNumber = roomNumber;

            dgvServices.Columns.Clear();
            dgvServices.Columns.Add("Услуга", "Услуга");
            dgvServices.Columns[0].Width = 400;
            dgvServices.ReadOnly = true;
            dgvServices.AllowUserToAddRows = false;
            dgvServices.AllowUserToDeleteRows = false;

            this.btnClose.Click += btnClose_Click;

            LoadCheck();
        }

        private void LoadCheck()
        {
            string sql = @"
        SELECT 
            Кл.Фамилия + ' ' + Кл.Имя AS Клиент,
            Н.Номер_комнаты AS Номер,
            К.Название AS Категория,
            Б.Дата_заезда,
            Б.Дата_выезда,
            dbo.fn_РассчитатьСтоимостьПроживания(@bookingId) AS Стоимость_проживания
        FROM Бронирование Б
        JOIN Клиент Кл ON Б.ID_клиента = Кл.ID_клиента
        JOIN Номер Н ON Б.ID_номера = Н.ID_номера
        JOIN Категория_номера К ON Н.ID_категории = К.ID_категории
        WHERE Б.ID_бронирования = @bookingId";

            SqlParameter[] pars = {
        new SqlParameter("@bookingId", _bookingId)
    };

            DataTable dt = DB.GetTable(sql, pars);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Чек не найден!");
                this.Close();
                return;
            }

            DataRow row = dt.Rows[0];

            lblClient.Text = $"Клиент: {row["Клиент"]}";
            lblRoom.Text = $"Номер: {row["Номер"]}";
            lblCategory.Text = $"Категория: {row["Категория"]}";
            DateTime plannedCheckIn = Convert.ToDateTime(row["Дата_заезда"]).AddDays(1);
            lblDates.Text = $"Заезд: {plannedCheckIn:dd.MM.yyyy HH:mm}  →  Выезд: {Convert.ToDateTime(row["Дата_выезда"]):dd.MM.yyyy HH:mm}";
            string servicesSql = @"
        SELECT 
            У.Название,
            У.Цена
        FROM Оказанная_услуга ОУ
        JOIN Услуга У ON ОУ.ID_услуги = У.ID_услуги
        WHERE ОУ.ID_бронирования = @bookingId
        ORDER BY У.Название";

            SqlParameter[] servicesPars = {
        new SqlParameter("@bookingId", _bookingId)
    };

            DataTable servicesDt = DB.GetTable(servicesSql, servicesPars);

            dgvServices.Rows.Clear();
            decimal totalServices = 0;

            foreach (DataRow serviceRow in servicesDt.Rows)
            {
                string name = serviceRow["Название"].ToString();
                dgvServices.Rows.Add(name);
                totalServices += Convert.ToDecimal(serviceRow["Цена"]);
            }

            if (dgvServices.Rows.Count == 0)
            {
                dgvServices.Rows.Add("(услуг не было)");
            }

            decimal totalStay = Convert.ToDecimal(row["Стоимость_проживания"]);

            string totalSql = "SELECT dbo.fn_ПолучитьИтогоСчет(@bookingId)";
            SqlParameter[] totalPars = {
        new SqlParameter("@bookingId", _bookingId)
    };
            object totalResult = DB.GetScalar(totalSql, totalPars);
            decimal total = totalResult != DBNull.Value ? Convert.ToDecimal(totalResult) : 0;

            lblTotalStay.Text = $"Проживание: {totalStay:F2} руб.";
            lblTotalServices.Text = $"Услуги: {totalServices:F2} руб.";
            lblTotal.Text = $"ИТОГО: {total:F2} руб.";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
