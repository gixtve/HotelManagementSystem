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
    public partial class ClientHistoryForm : Form
    {
        private int _clientId;
        private string _clientName;

        public ClientHistoryForm(int clientId, string clientName)
        {
            InitializeComponent();
            _clientId = clientId;
            _clientName = clientName;

            this.Text = $"История проживаний: {_clientName}";
            LoadHistory();
        }

        private void LoadHistory()
        {
            string sql = @"
        SELECT 
            [ФИО Клиента],
            FORMAT(DATEADD(day, 1, Б.Дата_заезда), 'dd.MM.yyyy HH:mm') AS [Дата заезда]
            FORMAT(Дата_выезда, 'dd.MM.yyyy HH:mm') AS [Дата выезда],
            Номер_комнаты AS Номер,
            Категория,
            Корпус,
            Статус,
            Услуги,
            Стоимость_услуг AS [Стоимость услуг, руб.]
        FROM vw_ИсторияСУслугами
        WHERE ID_клиента = @clientId
        ORDER BY Дата_заезда DESC";

            SqlParameter[] pars = {
        new SqlParameter("@clientId", _clientId)
    };

            dgvHistory.DataSource = DB.GetTable(sql, pars);

            
            if (dgvHistory.Columns["Статус"] != null)
            {
                foreach (DataGridViewRow row in dgvHistory.Rows)
                {
                    if (row.Cells["Статус"].Value != null)
                    {
                        string status = row.Cells["Статус"].Value.ToString();
                        switch (status)
                        {
                            case "Ожидает подтверждения":
                                row.DefaultCellStyle.BackColor = Color.LightYellow;
                                break;
                            case "Подтверждено":
                                row.DefaultCellStyle.BackColor = Color.LightBlue;
                                break;
                            case "Заселен":
                                row.DefaultCellStyle.BackColor = Color.LightGreen;
                                break;
                            case "Завершено":
                                row.DefaultCellStyle.BackColor = Color.LightGray;
                                break;
                            case "Отменено":
                                row.DefaultCellStyle.BackColor = Color.LightPink;
                                break;
                        }
                    }
                }
            }

            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}