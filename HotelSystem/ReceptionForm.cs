
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelSystem
{
    public partial class ReceptionForm : Form
    {
        private Form1 _mainForm;
        private int selectedRoomId = -1;
        private int _selectedBookingId = -1;
        
        public ReceptionForm(Form1 mainForm)
        {
            InitializeComponent();
            _mainForm = mainForm;
            this.tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            this.txtSearchClient.TextChanged += txtSearchClient_TextChanged;
            this.btnHistory.Click += btnHistory_Click;
            this.btnRefreshJournal.Click += btnRefreshJournal_Click;
            this.btnSaveClient.Click += btnSaveClient_Click;
            this.btnCancelBooking.Click += btnCancelBooking_Click;
            this.btnLogout.Click += btnLogout_Click;
            this.FormClosing += ReceptionForm_FormClosing;
            this.btnAddService.Click += btnAddService_Click;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvRooms.SelectedRows.Count == 0)
            {
                MessageBox.Show("Пожалуйста, сначала выберите номер в таблице!");
                return;
            }

            selectedRoomId = Convert.ToInt32(dgvRooms.SelectedRows[0].Cells["ID_номера"].Value);
            ClientManagerForm form = new ClientManagerForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                int clientId = form.SelectedClientId;

                string sql = @"INSERT INTO Бронирование (ID_номера, ID_клиента, Дата_заезда, Дата_выезда) 
                               VALUES (@r, @c, @in, @out)";

                SqlParameter[] pars = {
                    new SqlParameter("@r", selectedRoomId),
                    new SqlParameter("@c", clientId),
                    new SqlParameter("@in", dtpCheckIn.Value),
                    new SqlParameter("@out", dtpCheckOut.Value)
                };

                DB.Execute(sql, pars);
                MessageBox.Show("Бронирование успешно создано! Статус: Ожидает подтверждения.");
                LoadJournal();
            }
        }

        private void btnFindRooms_Click(object sender, EventArgs e)
        {
            if (dtpCheckOut.Value <= dtpCheckIn.Value)
            {
                MessageBox.Show("Ошибка: Время выезда должно быть ПОЗЖЕ времени заезда!");
                return;
            }

            string sql = @"
        SELECT N.ID_номера, N.Номер_комнаты, K.Название AS Категория, 
               Cl.Название AS Звёздность, Co.Название AS Корпус, 
               K.Базовая_цена AS Цена_за_сутки
        FROM Номер N
        JOIN Категория_номера K ON N.ID_категории = K.ID_категории
        JOIN Корпус Co ON N.ID_корпуса = Co.ID_корпуса
        JOIN Класс Cl ON Co.ID_класса = Cl.ID_класса
        WHERE N.ID_корпуса = @corpId
          AND N.ID_номера NOT IN (
              SELECT ID_номера FROM Бронирование 
              WHERE Дата_заезда < @out AND Дата_выезда > @in
                AND NOT EXISTS (
                    SELECT 1 FROM Отмена WHERE ID_бронирования = Бронирование.ID_бронирования
                )
          )
        ORDER BY N.Номер_комнаты";

            SqlParameter[] pars = {
        new SqlParameter("@corpId", _mainForm.UserCorpId),
        new SqlParameter("@in", dtpCheckIn.Value),
        new SqlParameter("@out", dtpCheckOut.Value)
    };

            dgvRooms.DataSource = DB.GetTable(sql, pars);

            if (dgvRooms.Columns["ID_номера"] != null)
                dgvRooms.Columns["ID_номера"].Visible = false;
        }

        

        private void LoadJournal()
        {
            LoadArrivals();      // Заезды сегодня
            LoadDepartures();    // Выезды сегодня
            LoadAllBookings();   // Все брони со статусами
        }
        
        private void LoadArrivals()
        {
            string sql = @"
        SELECT 
            Б.ID_бронирования,
            Кл.Фамилия + ' ' + Кл.Имя AS Клиент,
            Н.Номер_комнаты AS Номер,
            К.Название AS Категория,
            FORMAT(Б.Дата_заезда, 'dd.MM.yyyy HH:mm') AS [Дата и время заезда],
            CASE 
                WHEN EXISTS (SELECT 1 FROM Подтвержденные_брони WHERE ID_бронирования = Б.ID_бронирования) 
                    THEN 'Подтверждено'
                ELSE 'Ожидает подтверждения'
            END AS Статус
        FROM Бронирование Б
        JOIN Номер Н ON Б.ID_номера = Н.ID_номера
        JOIN Категория_номера К ON Н.ID_категории = К.ID_категории
        JOIN Клиент Кл ON Б.ID_клиента = Кл.ID_клиента
        WHERE Н.ID_корпуса = @corpId
          AND CAST(Б.Дата_заезда AS DATE) = CAST(GETDATE() AS DATE)
          AND Б.Дата_выезда > GETDATE()
          AND NOT EXISTS (
              SELECT 1 FROM Отмена WHERE ID_бронирования = Б.ID_бронирования
          )
        ORDER BY Б.Дата_заезда";

            dgvArrivals.DataSource = DB.GetTable(sql, new SqlParameter[] {
        new SqlParameter("@corpId", _mainForm.UserCorpId)
    });

            if (dgvArrivals.Columns["ID_бронирования"] != null)
                dgvArrivals.Columns["ID_бронирования"].Visible = false;
        }

        
        private void LoadDepartures()
        {
            string sql = @"
        SELECT 
            Б.ID_бронирования,
            Кл.Фамилия + ' ' + Кл.Имя AS Клиент,
            Н.Номер_комнаты AS Номер,
            К.Название AS Категория,
            FORMAT(Б.Дата_выезда, 'dd.MM.yyyy HH:mm') AS [Дата и время выезда]
        FROM Бронирование Б
        JOIN Номер Н ON Б.ID_номера = Н.ID_номера
        JOIN Категория_номера К ON Н.ID_категории = К.ID_категории
        JOIN Клиент Кл ON Б.ID_клиента = Кл.ID_клиента
        WHERE Н.ID_корпуса = @corpId
          AND CAST(Б.Дата_выезда AS DATE) = CAST(GETDATE() AS DATE)
          AND Б.Дата_выезда > GETDATE()
        ORDER BY Б.Дата_выезда";

            dgvDepartures.DataSource = DB.GetTable(sql, new SqlParameter[] {
        new SqlParameter("@corpId", _mainForm.UserCorpId)
    });

            if (dgvDepartures.Columns["ID_бронирования"] != null)
                dgvDepartures.Columns["ID_бронирования"].Visible = false;
        }

        
        private void LoadAllBookings()
        {
            string sql = @"
    SELECT 
        Б.ID_бронирования,
        Кл.Фамилия + ' ' + Кл.Имя AS Клиент,
        Н.Номер_комнаты AS Номер,
        К.Название AS Категория,
        FORMAT(DATEADD(day, 1, Б.Дата_заезда), 'dd.MM.yyyy HH:mm') AS [Дата и время заезда],
        FORMAT(Б.Дата_выезда, 'dd.MM.yyyy HH:mm') AS [Дата и время выезда],
        CASE 
            WHEN EXISTS (SELECT 1 FROM Отмена WHERE ID_бронирования = Б.ID_бронирования) THEN 'Отменено'
            WHEN Б.Дата_выезда <= GETDATE() 
                AND DATEADD(hour, 2, Б.Дата_выезда) > GETDATE() THEN 'На уборке'
            WHEN EXISTS (SELECT 1 FROM Подтвержденные_брони WHERE ID_бронирования = Б.ID_бронирования) 
                AND Б.Дата_заезда <= GETDATE() AND Б.Дата_выезда > GETDATE() THEN 'Заселен'
            WHEN EXISTS (SELECT 1 FROM Подтвержденные_брони WHERE ID_бронирования = Б.ID_бронирования) 
                THEN 'Подтверждено'
            WHEN Б.Дата_выезда <= GETDATE() THEN 'Завершено'
            ELSE 'Ожидает подтверждения'
        END AS Статус
    FROM Бронирование Б
    JOIN Номер Н ON Б.ID_номера = Н.ID_номера
    JOIN Категория_номера К ON Н.ID_категории = К.ID_категории
    JOIN Клиент Кл ON Б.ID_клиента = Кл.ID_клиента
    WHERE Н.ID_корпуса = @corpId
      AND Б.Дата_выезда >= CAST(GETDATE() AS DATE)
      AND NOT EXISTS (
          SELECT 1 FROM Отмена WHERE ID_бронирования = Б.ID_бронирования
      )
    ORDER BY Б.Дата_заезда DESC";

            dgvAllBookings.DataSource = DB.GetTable(sql, new SqlParameter[] {
        new SqlParameter("@corpId", _mainForm.UserCorpId)
    });

            
            if (dgvAllBookings.Columns["Статус"] != null)
            {
                foreach (DataGridViewRow row in dgvAllBookings.Rows)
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
                            case "На уборке":
                                row.DefaultCellStyle.BackColor = Color.LightGray;
                                break;
                            case "Завершено":
                                row.DefaultCellStyle.BackColor = Color.WhiteSmoke;
                                break;
                            case "Отменено":
                                row.DefaultCellStyle.BackColor = Color.LightPink;
                                break;
                        }
                    }
                }
            }

            if (dgvAllBookings.Columns["ID_бронирования"] != null)
                dgvAllBookings.Columns["ID_бронирования"].Visible = false;
        
        }


        
        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            if (dgvArrivals.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите гостя из списка заездов!");
                return;
            }

            DataGridViewRow row = dgvArrivals.SelectedRows[0];
            int bookingId = Convert.ToInt32(row.Cells["ID_бронирования"].Value);
            string clientName = row.Cells["Клиент"].Value.ToString();
            string roomNumber = row.Cells["Номер"].Value.ToString();

            
            string status = row.Cells["Статус"].Value?.ToString();
            if (status != "Подтверждено")
            {
                MessageBox.Show($"Нельзя заселить: статус '{status}'. Только 'Подтверждено'.");
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Заселить {clientName} в номер {roomNumber}?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                
                string updateSql = @"
            UPDATE Бронирование 
            SET Дата_заезда = DATEADD(day, -1, GETDATE()) 
            WHERE ID_бронирования = @id";

                DB.Execute(updateSql, new SqlParameter[] {
            new SqlParameter("@id", bookingId)
        });

                MessageBox.Show($"Гость {clientName} заселен!");
                LoadJournal();
            }
        }

        
        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (dgvDepartures.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите гостя из списка выездов!");
                return;
            }

            DataGridViewRow row = dgvDepartures.SelectedRows[0];
            int bookingId = Convert.ToInt32(row.Cells["ID_бронирования"].Value);
            string clientName = row.Cells["Клиент"].Value.ToString();
            string roomNumber = row.Cells["Номер"].Value.ToString();

            
            CheckForm check = new CheckForm(bookingId, clientName, roomNumber);
            check.ShowDialog();

           
            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите выселить гостя {clientName} из номера {roomNumber}?",
                "Подтверждение выселения",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string updateSql = @"
            UPDATE Бронирование 
            SET Дата_выезда = GETDATE() 
            WHERE ID_бронирования = @id";

                DB.Execute(updateSql, new SqlParameter[] {
            new SqlParameter("@id", bookingId)
        });

                MessageBox.Show($"Гость {clientName} выселен из номера {roomNumber}.\nНомер переведен в статус 'На уборке'.");
                LoadJournal();
            }
        }


        
        private void btnRefreshJournal_Click(object sender, EventArgs e)
        {
            LoadJournal();
        }

       
        private void LoadAllClients()
        {
            string sql = @"
        SELECT 
            ID_клиента,
            Фамилия,
            Имя,
            Отчество,
            Телефон,
            email,
            Паспортные_данные,
            FORMAT(Дата_регистрации, 'dd.MM.yyyy') AS [Дата регистрации]
        FROM Клиент
        ORDER BY Фамилия, Имя";

            dgvClients.DataSource = DB.GetTable(sql);

            
            if (dgvClients.Columns["ID_клиента"] != null)
                dgvClients.Columns["ID_клиента"].Visible = false;

        }

        
        private void txtSearchClient_TextChanged(object sender, EventArgs e)
        {
            string searchText = txtSearchClient.Text.Trim();

            if (string.IsNullOrEmpty(searchText))
            {
                LoadAllClients();
                return;
            }

            string sql = @"
        SELECT 
            ID_клиента,
            Фамилия,
            Имя,
            Отчество,
            Телефон,
            email,
            Паспортные_данные,
            FORMAT(Дата_регистрации, 'dd.MM.yyyy') AS [Дата регистрации]
        FROM Клиент
        WHERE Фамилия LIKE @search
           OR Имя LIKE @search
           OR Отчество LIKE @search
           OR Телефон LIKE @search
           OR Паспортные_данные LIKE @search
        ORDER BY Фамилия, Имя";

            SqlParameter[] pars = {
        new SqlParameter("@search", "%" + searchText + "%")
    };

            dgvClients.DataSource = DB.GetTable(sql, pars);

            if (dgvClients.Columns["ID_клиента"] != null)
                dgvClients.Columns["ID_клиента"].Visible = false;
        }

        
        private void btnHistory_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите клиента для просмотра истории!");
                return;
            }

            DataGridViewRow row = dgvClients.SelectedRows[0];
            int clientId = Convert.ToInt32(row.Cells["ID_клиента"].Value);
            string clientName = row.Cells["Фамилия"].Value + " " + row.Cells["Имя"].Value;

            ClientHistoryForm historyForm = new ClientHistoryForm(clientId, clientName);
            historyForm.ShowDialog();
        }

        
        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 1) 
            {
                LoadJournal();
            }
            else if (tabControl1.SelectedIndex == 2) 
            {
                LoadAllClients();
            }
            else if (tabControl1.SelectedIndex == 3) 
            {
                LoadRoomGrid();
            }
        }

        
        private void btnSaveClient_Click(object sender, EventArgs e)
        {
            try
            {
                
                dgvClients.EndEdit();

               
                foreach (DataGridViewRow row in dgvClients.Rows)
                {
                    
                    if (row.IsNewRow) continue;

                    
                    int clientId = Convert.ToInt32(row.Cells["ID_клиента"].Value);

                    
                    string surname = row.Cells["Фамилия"].Value?.ToString() ?? "";
                    string name = row.Cells["Имя"].Value?.ToString() ?? "";
                    string patronymic = row.Cells["Отчество"].Value?.ToString() ?? "";
                    string phone = row.Cells["Телефон"].Value?.ToString() ?? "";
                    string email = row.Cells["email"].Value?.ToString() ?? "";
                    string passport = row.Cells["Паспортные_данные"].Value?.ToString() ?? "";

                    
                    if (string.IsNullOrWhiteSpace(surname) ||
                        string.IsNullOrWhiteSpace(name) ||
                        string.IsNullOrWhiteSpace(phone) ||
                        string.IsNullOrWhiteSpace(passport))
                    {
                        MessageBox.Show($"У клиента {surname} {name} не заполнены обязательные поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string checkSql = "SELECT COUNT(*) FROM Клиент WHERE Паспортные_данные = @passport AND ID_клиента != @id";
                    SqlParameter[] checkPars = {
                new SqlParameter("@passport", passport),
                new SqlParameter("@id", clientId)
            };
                    int count = Convert.ToInt32(DB.GetScalar(checkSql, checkPars));
                    if (count > 0)
                    {
                        MessageBox.Show($"Клиент с паспортом {passport} уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    
                    string updateSql = @"
                UPDATE Клиент 
                SET 
                    Фамилия = @surname,
                    Имя = @name,
                    Отчество = @patronymic,
                    Телефон = @phone,
                    email = @email,
                    Паспортные_данные = @passport
                WHERE ID_клиента = @id";

                    SqlParameter[] pars = {
                new SqlParameter("@surname", surname),
                new SqlParameter("@name", name),
                new SqlParameter("@patronymic", string.IsNullOrWhiteSpace(patronymic) ? (object)DBNull.Value : patronymic),
                new SqlParameter("@phone", phone),
                new SqlParameter("@email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email),
                new SqlParameter("@passport", passport),
                new SqlParameter("@id", clientId)
            };

                    DB.Execute(updateSql, pars);
                }

                MessageBox.Show("Все изменения успешно сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                
                txtSearchClient_TextChanged(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadRoomGrid()
        {
            string sql = @"
        SELECT 
            ID_номера,
            Корпус,
            Номер,
            Категория,
            Этаж,
            [Цена за сутки],
            [Текущий статус] AS Статус
        FROM vw_СеткаНомеров
        WHERE Корпус = (SELECT Название FROM Корпус WHERE ID_корпуса = @corpId)
        ORDER BY Номер";

            dgvRoomGrid.DataSource = DB.GetTable(sql, new SqlParameter[] {
        new SqlParameter("@corpId", _mainForm.UserCorpId)
    });

            
            if (dgvRoomGrid.Columns["Статус"] != null)
            {
                foreach (DataGridViewRow row in dgvRoomGrid.Rows)
                {
                    if (row.Cells["Статус"].Value != null)
                    {
                        string status = row.Cells["Статус"].Value.ToString();
                        switch (status)
                        {
                            case "Свободен":
                                row.DefaultCellStyle.BackColor = Color.LightGreen;
                                break;
                            case "Забронирован":
                                row.DefaultCellStyle.BackColor = Color.LightYellow;
                                break;
                            case "Занят":
                                row.DefaultCellStyle.BackColor = Color.LightPink;
                                break;
                            case "На уборке":
                                row.DefaultCellStyle.BackColor = Color.LightGray;
                                break;
                        }
                    }
                }
            }

            if (dgvRoomGrid.Columns["ID_номера"] != null)
                dgvRoomGrid.Columns["ID_номера"].Visible = false;
        }
        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (dgvAllBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите бронь для отмены!");
                return;
            }

            DataGridViewRow row = dgvAllBookings.SelectedRows[0];
            string status = row.Cells["Статус"].Value.ToString();

            if (status == "Заселен" || status == "Выселен (На уборке)" || status == "Завершено")
            {
                MessageBox.Show($"Невозможно отменить: статус '{status}'");
                return;
            }

            if (status == "Отменено")
            {
                MessageBox.Show("Эта бронь уже отменена!");
                return;
            }

            int bookingId = Convert.ToInt32(row.Cells["ID_бронирования"].Value);
            string clientName = row.Cells["Клиент"].Value.ToString();
            string roomNumber = row.Cells["Номер"].Value.ToString();

            
            string checkSql = @"
        SELECT 
            Б.Дата_заезда,
            Н.ID_корпуса,
            КН.Базовая_цена
        FROM Бронирование Б
        JOIN Номер Н ON Б.ID_номера = Н.ID_номера
        JOIN Категория_номера КН ON Н.ID_категории = КН.ID_категории
        WHERE Б.ID_бронирования = @id";

            SqlParameter[] checkPars = { new SqlParameter("@id", bookingId) };
            DataTable dt = DB.GetTable(checkSql, checkPars);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Бронь не найдена!");
                return;
            }

            DateTime checkInDate = Convert.ToDateTime(dt.Rows[0]["Дата_заезда"]);
            int daysUntilCheckIn = (checkInDate - DateTime.Now).Days;
            int corpId = Convert.ToInt32(dt.Rows[0]["ID_корпуса"]);
            decimal roomPrice = Convert.ToDecimal(dt.Rows[0]["Базовая_цена"]);

            
            string penaltyCheckSql = "SELECT dbo.fn_ПроверитьШтрафПриОтмене(@id)";
            SqlParameter[] penaltyCheckPars = { new SqlParameter("@id", bookingId) };
            int hasPenalty = Convert.ToInt32(DB.GetScalar(penaltyCheckSql, penaltyCheckPars));
            bool hasPenaltyBool = hasPenalty == 1;

            string warningMessage = "";

            if (hasPenaltyBool && daysUntilCheckIn >= 0)
            {
                warningMessage = $"ВНИМАНИЕ! До заезда осталось {daysUntilCheckIn} дней.\n" +
                                 $"При отмене менее чем за 7 дней до заезда взимается штраф!\n" +
                                 $"Сумма штрафа: {roomPrice:F2} руб. (стоимость 1 дня)\n\n" +
                                 $"Клиент: {clientName}\n" +
                                 $"Номер: {roomNumber}\n\n" +
                                 "Вы уверены, что хотите отменить бронь?";
            }
            else if (daysUntilCheckIn < 0)
            {
                MessageBox.Show("Дата заезда уже прошла! Отмена невозможна.");
                return;
            }
            else
            {
                warningMessage = $"Отмена без штрафа. До заезда осталось {daysUntilCheckIn} дней.\n\n" +
                                 $"Клиент: {clientName}\n" +
                                 $"Номер: {roomNumber}\n\n" +
                                 "Отменить бронь?";
            }

            DialogResult result = MessageBox.Show(
                warningMessage,
                hasPenaltyBool ? "Отмена со штрафом" : "Отмена брони",
                MessageBoxButtons.YesNo,
                hasPenaltyBool ? MessageBoxIcon.Warning : MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
               
                string sql = @"
            INSERT INTO Отмена (ID_бронирования, Дата_отмены)
            VALUES (@id, GETDATE())";

                DB.Execute(sql, new SqlParameter[] {
            new SqlParameter("@id", bookingId)
        });
                LoadJournal();

                
                if (hasPenaltyBool)
{
                    string getServiceSql = "SELECT ID_услуги FROM Услуга WHERE Название = N'Штраф за отмену'";
                    object serviceIdObj = DB.GetScalar(getServiceSql);

                    if (serviceIdObj != null && serviceIdObj != DBNull.Value)
                    {
                        int serviceId = Convert.ToInt32(serviceIdObj);

                        string checkCorpSql = @"
            SELECT COUNT(*) FROM Услуги_корпуса 
            WHERE ID_корпуса = @corpId AND ID_услуги = @serviceId";

                        SqlParameter[] checkCorpPars = {
            new SqlParameter("@corpId", corpId),
            new SqlParameter("@serviceId", serviceId)
        };

                        int count = Convert.ToInt32(DB.GetScalar(checkCorpSql, checkCorpPars));

                        if (count == 0)
                        {
                            string addCorpSql = @"
                INSERT INTO Услуги_корпуса (ID_корпуса, ID_услуги)
                VALUES (@corpId, @serviceId)";

                            DB.Execute(addCorpSql, new SqlParameter[] {
                new SqlParameter("@corpId", corpId),
                new SqlParameter("@serviceId", serviceId)
            });
                        }

                        string addPenaltySql = @"
            INSERT INTO Оказанная_услуга (ID_услуги, ID_корпуса, ID_бронирования)
            VALUES (@serviceId, @corpId, @bookingId)";

                        DB.Execute(addPenaltySql, new SqlParameter[] {
            new SqlParameter("@serviceId", serviceId),
            new SqlParameter("@corpId", corpId),
            new SqlParameter("@bookingId", bookingId)
        });

                        MessageBox.Show($"Бронь отменена со штрафом {roomPrice:F2} руб.\n" +
                                       $"Клиент: {clientName}\n" +
                                       $"Номер: {roomNumber}",
                                       "Отмена со штрафом",
                                       MessageBoxButtons.OK,
                                       MessageBoxIcon.Warning);
                    }
                }
            } 

            }
        private void btnRefreshGrid_Click(object sender, EventArgs e)
        {
            LoadRoomGrid();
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
        private void ReceptionForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            if (_mainForm != null && !_mainForm.Visible)
            {
                _mainForm.Show();
                _mainForm.ClearFields();
            }
        }

        private void btnAddService_Click(object sender, EventArgs e)
        {
            if (dgvAllBookings.SelectedRows.Count == 0) return;

            
            int selectedBookingId = Convert.ToInt32(dgvAllBookings.SelectedRows[0].Cells["ID_бронирования"].Value);


            DataGridViewRow row = dgvAllBookings.SelectedRows[0];
            string status = row.Cells["Статус"].Value?.ToString();
            if (status != "Заселен")
            {
                MessageBox.Show($"Невозможно добавить услуги: статус '{status}'. Услуги можно добавлять только заселенным гостям.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int bookingId = Convert.ToInt32(row.Cells["ID_бронирования"].Value);
            string clientName = row.Cells["Клиент"].Value.ToString();
            string roomNumber = row.Cells["Номер"].Value.ToString();

            
            string corpSql = @"
        SELECT Н.ID_корпуса 
        FROM Бронирование Б
        JOIN Номер Н ON Б.ID_номера = Н.ID_номера
        WHERE Б.ID_бронирования = @id";

            SqlParameter[] corpPars = { new SqlParameter("@id", bookingId) };
            DataTable corpDt = DB.GetTable(corpSql, corpPars);
            int corpId = Convert.ToInt32(corpDt.Rows[0]["ID_корпуса"]);

            
            AddServiceForm form = new AddServiceForm(bookingId, clientName, roomNumber, corpId);
            if (form.ShowDialog() == DialogResult.OK || true) 
            {
                
                LoadJournal();
            }
        }
    }
}