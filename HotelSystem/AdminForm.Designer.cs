namespace HotelSystem
{
    partial class AdminForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label6 = new System.Windows.Forms.Label();
            this.btnEmployees = new System.Windows.Forms.Button();
            this.btnServices = new System.Windows.Forms.Button();
            this.btnRooms = new System.Windows.Forms.Button();
            this.btnCategories = new System.Windows.Forms.Button();
            this.btnCorps = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.btnIncome = new System.Windows.Forms.Button();
            this.btnPopularity = new System.Windows.Forms.Button();
            this.btnOccupancy = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.btnConfirmBooking = new System.Windows.Forms.Button();
            this.dgvPending = new System.Windows.Forms.DataGridView();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(939, 585);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.btnEmployees);
            this.tabPage1.Controls.Add(this.btnServices);
            this.tabPage1.Controls.Add(this.btnRooms);
            this.tabPage1.Controls.Add(this.btnCategories);
            this.tabPage1.Controls.Add(this.btnCorps);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(931, 556);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Справочники";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label6.Location = new System.Drawing.Point(63, 27);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(806, 29);
            this.label6.TabIndex = 10;
            this.label6.Text = "Выберите нужный раздел для просмотра и редактирования данных";
            // 
            // btnEmployees
            // 
            this.btnEmployees.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnEmployees.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnEmployees.Location = new System.Drawing.Point(518, 231);
            this.btnEmployees.Name = "btnEmployees";
            this.btnEmployees.Size = new System.Drawing.Size(223, 68);
            this.btnEmployees.TabIndex = 9;
            this.btnEmployees.Text = "Сотрудники";
            this.btnEmployees.UseCompatibleTextRendering = true;
            this.btnEmployees.UseVisualStyleBackColor = true;
            // 
            // btnServices
            // 
            this.btnServices.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnServices.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnServices.Location = new System.Drawing.Point(180, 231);
            this.btnServices.Name = "btnServices";
            this.btnServices.Size = new System.Drawing.Size(223, 68);
            this.btnServices.TabIndex = 8;
            this.btnServices.Text = "Услуги";
            this.btnServices.UseCompatibleTextRendering = true;
            this.btnServices.UseVisualStyleBackColor = true;
            // 
            // btnRooms
            // 
            this.btnRooms.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnRooms.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnRooms.Location = new System.Drawing.Point(646, 97);
            this.btnRooms.Name = "btnRooms";
            this.btnRooms.Size = new System.Drawing.Size(223, 68);
            this.btnRooms.TabIndex = 7;
            this.btnRooms.Text = "Номера";
            this.btnRooms.UseCompatibleTextRendering = true;
            this.btnRooms.UseVisualStyleBackColor = true;
            // 
            // btnCategories
            // 
            this.btnCategories.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnCategories.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCategories.Location = new System.Drawing.Point(358, 96);
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.Size = new System.Drawing.Size(223, 69);
            this.btnCategories.TabIndex = 6;
            this.btnCategories.Text = "Категории номеров\t";
            this.btnCategories.UseCompatibleTextRendering = true;
            this.btnCategories.UseVisualStyleBackColor = true;
            // 
            // btnCorps
            // 
            this.btnCorps.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnCorps.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCorps.Location = new System.Drawing.Point(53, 96);
            this.btnCorps.Name = "btnCorps";
            this.btnCorps.Size = new System.Drawing.Size(223, 69);
            this.btnCorps.TabIndex = 5;
            this.btnCorps.Text = "Корпус";
            this.btnCorps.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.btnIncome);
            this.tabPage2.Controls.Add(this.btnPopularity);
            this.tabPage2.Controls.Add(this.btnOccupancy);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(931, 556);
            this.tabPage2.TabIndex = 3;
            this.tabPage2.Text = "Отчеты";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // btnIncome
            // 
            this.btnIncome.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnIncome.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnIncome.Location = new System.Drawing.Point(641, 29);
            this.btnIncome.Name = "btnIncome";
            this.btnIncome.Size = new System.Drawing.Size(223, 69);
            this.btnIncome.TabIndex = 15;
            this.btnIncome.Text = "Доходы по корпусам";
            this.btnIncome.UseVisualStyleBackColor = true;
            this.btnIncome.Click += new System.EventHandler(this.btnIncome_Click);
            // 
            // btnPopularity
            // 
            this.btnPopularity.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnPopularity.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnPopularity.Location = new System.Drawing.Point(341, 29);
            this.btnPopularity.Name = "btnPopularity";
            this.btnPopularity.Size = new System.Drawing.Size(223, 69);
            this.btnPopularity.TabIndex = 14;
            this.btnPopularity.Text = "Популярность категорий";
            this.btnPopularity.UseVisualStyleBackColor = true;
            this.btnPopularity.Click += new System.EventHandler(this.btnPopularity_Click);
            // 
            // btnOccupancy
            // 
            this.btnOccupancy.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnOccupancy.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnOccupancy.Location = new System.Drawing.Point(49, 29);
            this.btnOccupancy.Name = "btnOccupancy";
            this.btnOccupancy.Size = new System.Drawing.Size(223, 69);
            this.btnOccupancy.TabIndex = 13;
            this.btnOccupancy.Text = "Загрузка номеров";
            this.btnOccupancy.UseVisualStyleBackColor = true;
            this.btnOccupancy.Click += new System.EventHandler(this.btnOccupancy_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.btnConfirmBooking);
            this.tabPage3.Controls.Add(this.dgvPending);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(931, 556);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Управление бронями";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // btnConfirmBooking
            // 
            this.btnConfirmBooking.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnConfirmBooking.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnConfirmBooking.Location = new System.Drawing.Point(308, 482);
            this.btnConfirmBooking.Name = "btnConfirmBooking";
            this.btnConfirmBooking.Size = new System.Drawing.Size(249, 66);
            this.btnConfirmBooking.TabIndex = 12;
            this.btnConfirmBooking.Text = "Подтвердить";
            this.btnConfirmBooking.UseVisualStyleBackColor = true;
            this.btnConfirmBooking.Click += new System.EventHandler(this.btnConfirmBooking_Click);
            // 
            // dgvPending
            // 
            this.dgvPending.AllowUserToAddRows = false;
            this.dgvPending.AllowUserToDeleteRows = false;
            this.dgvPending.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPending.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPending.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPending.Location = new System.Drawing.Point(8, 14);
            this.dgvPending.Name = "dgvPending";
            this.dgvPending.ReadOnly = true;
            this.dgvPending.RowHeadersWidth = 51;
            this.dgvPending.RowTemplate.Height = 24;
            this.dgvPending.Size = new System.Drawing.Size(915, 455);
            this.dgvPending.TabIndex = 11;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnLogout.Location = new System.Drawing.Point(6, 0);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(110, 38);
            this.btnLogout.TabIndex = 11;
            this.btnLogout.Text = "Выйти";
            this.btnLogout.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.SystemColors.MenuBar;
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Location = new System.Drawing.Point(816, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(122, 38);
            this.panel1.TabIndex = 1;
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(939, 585);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.tabControl1);
            this.Name = "AdminForm";
            this.Text = "Информационная система гостиничного комплекса (администратор)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AdminForm_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPending)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dgvPending;
        private System.Windows.Forms.Button btnConfirmBooking;
        private System.Windows.Forms.Button btnCorps;
        private System.Windows.Forms.Button btnCategories;
        private System.Windows.Forms.Button btnServices;
        private System.Windows.Forms.Button btnRooms;
        private System.Windows.Forms.Button btnEmployees;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnIncome;
        private System.Windows.Forms.Button btnPopularity;
        private System.Windows.Forms.Button btnOccupancy;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
    }
}