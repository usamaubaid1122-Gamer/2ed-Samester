namespace HMS_Desktop
{
    partial class MainMenu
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
            Label label1;
            Label label4;
            Fees = new TabPage();
            btnNewMonth = new Button();
            lstUnpaid = new ListBox();
            lstPaid = new ListBox();
            lblPaidUnpaid = new Label();
            lblTotalFees = new Label();
            Students = new TabPage();
            groupBox3 = new GroupBox();
            txtSearchId = new TextBox();
            lblSearchId = new Label();
            btnRemove = new Button();
            btnPayFee = new Button();
            btnAllocate = new Button();
            cmbRoom = new ComboBox();
            btnSearch = new Button();
            label6 = new Label();
            dgvStudents = new DataGridView();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            Column10 = new DataGridViewTextBoxColumn();
            Column11 = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            btnAddStudent = new Button();
            txtPhone = new TextBox();
            txtAge = new TextBox();
            lblPhone = new Label();
            lblAge = new Label();
            txtName = new TextBox();
            lblName = new Label();
            Rooms = new TabPage();
            lblHighest = new Label();
            lblRoomSummary = new Label();
            dgvRooms = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            grpAddRoom = new GroupBox();
            btnAddRoom = new Button();
            txtRent = new TextBox();
            txtCapacity = new TextBox();
            label5 = new Label();
            label3 = new Label();
            txtRoomNo = new TextBox();
            label = new Label();
            labels = new TabControl();
            label1 = new Label();
            label4 = new Label();
            Fees.SuspendLayout();
            Students.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            groupBox2.SuspendLayout();
            Rooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).BeginInit();
            grpAddRoom.SuspendLayout();
            labels.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 107);
            label1.Name = "label1";
            label1.Size = new Size(211, 20);
            label1.TabIndex = 2;
            label1.Text = "Students who PAID this month:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(415, 107);
            label4.Name = "label4";
            label4.Size = new Size(257, 20);
            label4.TabIndex = 3;
            label4.Text = "Students who are UNPAID this month:";
            // 
            // Fees
            // 
            Fees.Controls.Add(btnNewMonth);
            Fees.Controls.Add(lstUnpaid);
            Fees.Controls.Add(lstPaid);
            Fees.Controls.Add(label4);
            Fees.Controls.Add(label1);
            Fees.Controls.Add(lblPaidUnpaid);
            Fees.Controls.Add(lblTotalFees);
            Fees.Location = new Point(4, 29);
            Fees.Name = "Fees";
            Fees.Size = new Size(874, 520);
            Fees.TabIndex = 2;
            Fees.Text = "Fees";
            Fees.UseVisualStyleBackColor = true;
            // 
            // btnNewMonth
            // 
            btnNewMonth.Location = new Point(11, 457);
            btnNewMonth.Name = "btnNewMonth";
            btnNewMonth.Size = new Size(292, 29);
            btnNewMonth.TabIndex = 6;
            btnNewMonth.Text = "Start New Month (Reset Fees)";
            btnNewMonth.UseVisualStyleBackColor = true;
            // 
            // lstUnpaid
            // 
            lstUnpaid.FormattingEnabled = true;
            lstUnpaid.Location = new Point(415, 132);
            lstUnpaid.Name = "lstUnpaid";
            lstUnpaid.Size = new Size(375, 304);
            lstUnpaid.TabIndex = 5;
            // 
            // lstPaid
            // 
            lstPaid.FormattingEnabled = true;
            lstPaid.Location = new Point(11, 132);
            lstPaid.Name = "lstPaid";
            lstPaid.Size = new Size(375, 304);
            lstPaid.TabIndex = 4;
            // 
            // lblPaidUnpaid
            // 
            lblPaidUnpaid.AutoSize = true;
            lblPaidUnpaid.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaidUnpaid.Location = new Point(8, 50);
            lblPaidUnpaid.Name = "lblPaidUnpaid";
            lblPaidUnpaid.Size = new Size(51, 20);
            lblPaidUnpaid.TabIndex = 1;
            lblPaidUnpaid.Text = "label1";
            // 
            // lblTotalFees
            // 
            lblTotalFees.AutoSize = true;
            lblTotalFees.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalFees.Location = new Point(8, 13);
            lblTotalFees.Name = "lblTotalFees";
            lblTotalFees.Size = new Size(51, 20);
            lblTotalFees.TabIndex = 0;
            lblTotalFees.Text = "label1";
            // 
            // Students
            // 
            Students.Controls.Add(groupBox3);
            Students.Controls.Add(dgvStudents);
            Students.Controls.Add(groupBox2);
            Students.Location = new Point(4, 29);
            Students.Name = "Students";
            Students.Padding = new Padding(3);
            Students.Size = new Size(874, 520);
            Students.TabIndex = 1;
            Students.Text = "Students";
            Students.UseVisualStyleBackColor = true;
            Students.Click += Students_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtSearchId);
            groupBox3.Controls.Add(lblSearchId);
            groupBox3.Controls.Add(btnRemove);
            groupBox3.Controls.Add(btnPayFee);
            groupBox3.Controls.Add(btnAllocate);
            groupBox3.Controls.Add(cmbRoom);
            groupBox3.Controls.Add(btnSearch);
            groupBox3.Controls.Add(label6);
            groupBox3.Location = new Point(5, 109);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(860, 69);
            groupBox3.TabIndex = 14;
            groupBox3.TabStop = false;
            groupBox3.Text = "Select a student in the table, then use these buttons";
            groupBox3.Enter += groupBox3_Enter;
            // 
            // txtSearchId
            // 
            txtSearchId.Location = new Point(654, 30);
            txtSearchId.Name = "txtSearchId";
            txtSearchId.Size = new Size(97, 27);
            txtSearchId.TabIndex = 13;
            // 
            // lblSearchId
            // 
            lblSearchId.AutoSize = true;
            lblSearchId.Location = new Point(579, 33);
            lblSearchId.Name = "lblSearchId";
            lblSearchId.Size = new Size(75, 20);
            lblSearchId.TabIndex = 12;
            lblSearchId.Text = "Search ID:";
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(438, 29);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(135, 29);
            btnRemove.TabIndex = 10;
            btnRemove.Text = "Remove Student";
            btnRemove.UseVisualStyleBackColor = true;
            // 
            // btnPayFee
            // 
            btnPayFee.Location = new Point(311, 30);
            btnPayFee.Name = "btnPayFee";
            btnPayFee.Size = new Size(114, 29);
            btnPayFee.TabIndex = 9;
            btnPayFee.Text = "Pay Fee";
            btnPayFee.UseVisualStyleBackColor = true;
            btnPayFee.Click += btnPayFee_Click;
            // 
            // btnAllocate
            // 
            btnAllocate.Location = new Point(180, 30);
            btnAllocate.Name = "btnAllocate";
            btnAllocate.Size = new Size(118, 29);
            btnAllocate.TabIndex = 8;
            btnAllocate.Text = "Allocate Room";
            btnAllocate.UseVisualStyleBackColor = true;
            // 
            // cmbRoom
            // 
            cmbRoom.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoom.FormattingEnabled = true;
            cmbRoom.Location = new Point(84, 31);
            cmbRoom.Name = "cmbRoom";
            cmbRoom.Size = new Size(87, 28);
            cmbRoom.TabIndex = 7;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(752, 29);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(103, 29);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(26, 33);
            label6.Name = "label6";
            label6.Size = new Size(56, 20);
            label6.TabIndex = 0;
            label6.Text = "Room: ";
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.AllowUserToResizeColumns = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.BackgroundColor = SystemColors.ControlDarkDark;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Columns.AddRange(new DataGridViewColumn[] { Column6, Column7, Column8, Column9, Column10, Column11 });
            dgvStudents.Location = new Point(5, 197);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(860, 288);
            dgvStudents.TabIndex = 13;
            // 
            // Column6
            // 
            Column6.HeaderText = "ID";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            // 
            // Column7
            // 
            Column7.HeaderText = "Name";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            // 
            // Column8
            // 
            Column8.HeaderText = "Age";
            Column8.MinimumWidth = 6;
            Column8.Name = "Column8";
            Column8.ReadOnly = true;
            // 
            // Column9
            // 
            Column9.HeaderText = "Phone";
            Column9.MinimumWidth = 6;
            Column9.Name = "Column9";
            Column9.ReadOnly = true;
            // 
            // Column10
            // 
            Column10.HeaderText = "Room";
            Column10.MinimumWidth = 6;
            Column10.Name = "Column10";
            Column10.ReadOnly = true;
            // 
            // Column11
            // 
            Column11.HeaderText = "Fee";
            Column11.MinimumWidth = 6;
            Column11.Name = "Column11";
            Column11.ReadOnly = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnAddStudent);
            groupBox2.Controls.Add(txtPhone);
            groupBox2.Controls.Add(txtAge);
            groupBox2.Controls.Add(lblPhone);
            groupBox2.Controls.Add(lblAge);
            groupBox2.Controls.Add(txtName);
            groupBox2.Controls.Add(lblName);
            groupBox2.Location = new Point(5, 19);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(860, 69);
            groupBox2.TabIndex = 12;
            groupBox2.TabStop = false;
            groupBox2.Text = "Add Student";
            // 
            // btnAddStudent
            // 
            btnAddStudent.Location = new Point(706, 29);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(135, 29);
            btnAddStudent.TabIndex = 6;
            btnAddStudent.Text = "Add Student";
            btnAddStudent.UseVisualStyleBackColor = true;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(476, 33);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(210, 27);
            txtPhone.TabIndex = 5;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(273, 33);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(67, 27);
            txtAge.TabIndex = 4;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(346, 34);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(124, 20);
            lblPhone.TabIndex = 3;
            lblPhone.Text = "Phone (11 digits):";
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(228, 34);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(39, 20);
            lblAge.TabIndex = 2;
            lblAge.Text = "Age:";
            lblAge.Click += txtAge_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(84, 31);
            txtName.Name = "txtName";
            txtName.Size = new Size(138, 27);
            txtName.TabIndex = 1;
            txtName.TextChanged += textBox3_TextChanged;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(26, 33);
            lblName.Name = "lblName";
            lblName.Size = new Size(52, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Name:";
            // 
            // Rooms
            // 
            Rooms.Controls.Add(lblHighest);
            Rooms.Controls.Add(lblRoomSummary);
            Rooms.Controls.Add(dgvRooms);
            Rooms.Controls.Add(grpAddRoom);
            Rooms.Location = new Point(4, 29);
            Rooms.Name = "Rooms";
            Rooms.Padding = new Padding(3);
            Rooms.Size = new Size(874, 520);
            Rooms.TabIndex = 0;
            Rooms.Text = "Rooms";
            Rooms.UseVisualStyleBackColor = true;
            Rooms.Click += Rooms_Click;
            // 
            // lblHighest
            // 
            lblHighest.AutoSize = true;
            lblHighest.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHighest.Location = new Point(11, 486);
            lblHighest.Name = "lblHighest";
            lblHighest.Size = new Size(51, 20);
            lblHighest.TabIndex = 13;
            lblHighest.Text = "label4";
            lblHighest.Click += lblHighest_Click;
            // 
            // lblRoomSummary
            // 
            lblRoomSummary.AutoSize = true;
            lblRoomSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoomSummary.Location = new Point(11, 451);
            lblRoomSummary.Name = "lblRoomSummary";
            lblRoomSummary.Size = new Size(51, 20);
            lblRoomSummary.TabIndex = 12;
            lblRoomSummary.Text = "label4";
            // 
            // dgvRooms
            // 
            dgvRooms.AllowUserToAddRows = false;
            dgvRooms.AllowUserToDeleteRows = false;
            dgvRooms.AllowUserToResizeColumns = false;
            dgvRooms.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRooms.BackgroundColor = SystemColors.ControlDarkDark;
            dgvRooms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRooms.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5 });
            dgvRooms.Location = new Point(8, 92);
            dgvRooms.MultiSelect = false;
            dgvRooms.Name = "dgvRooms";
            dgvRooms.ReadOnly = true;
            dgvRooms.RowHeadersVisible = false;
            dgvRooms.RowHeadersWidth = 51;
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.Size = new Size(858, 349);
            dgvRooms.TabIndex = 11;
            // 
            // Column1
            // 
            Column1.HeaderText = "Room No";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "Capacity";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.HeaderText = "Occupied";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.HeaderText = "Seats Left";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // Column5
            // 
            Column5.HeaderText = "Rent";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // grpAddRoom
            // 
            grpAddRoom.Controls.Add(btnAddRoom);
            grpAddRoom.Controls.Add(txtRent);
            grpAddRoom.Controls.Add(txtCapacity);
            grpAddRoom.Controls.Add(label5);
            grpAddRoom.Controls.Add(label3);
            grpAddRoom.Controls.Add(txtRoomNo);
            grpAddRoom.Controls.Add(label);
            grpAddRoom.Location = new Point(8, 17);
            grpAddRoom.Name = "grpAddRoom";
            grpAddRoom.Size = new Size(860, 69);
            grpAddRoom.TabIndex = 10;
            grpAddRoom.TabStop = false;
            grpAddRoom.Text = "Add Room";
            grpAddRoom.Enter += groupBox1_Enter;
            // 
            // btnAddRoom
            // 
            btnAddRoom.Location = new Point(640, 29);
            btnAddRoom.Name = "btnAddRoom";
            btnAddRoom.Size = new Size(135, 29);
            btnAddRoom.TabIndex = 6;
            btnAddRoom.Text = "Add Room";
            btnAddRoom.UseVisualStyleBackColor = true;
            btnAddRoom.Click += btnAddRoom_Click_1;
            // 
            // txtRent
            // 
            txtRent.Location = new Point(496, 30);
            txtRent.Name = "txtRent";
            txtRent.Size = new Size(92, 27);
            txtRent.TabIndex = 5;
            // 
            // txtCapacity
            // 
            txtCapacity.Location = new Point(329, 30);
            txtCapacity.Name = "txtCapacity";
            txtCapacity.Size = new Size(92, 27);
            txtCapacity.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(448, 33);
            label5.Name = "label5";
            label5.Size = new Size(42, 20);
            label5.TabIndex = 3;
            label5.Text = "Rent:";
            label5.Click += label5_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(218, 33);
            label3.Name = "label3";
            label3.Size = new Size(105, 20);
            label3.TabIndex = 2;
            label3.Text = "Capacity (1-6):";
            // 
            // txtRoomNo
            // 
            txtRoomNo.Location = new Point(108, 30);
            txtRoomNo.Name = "txtRoomNo";
            txtRoomNo.Size = new Size(92, 27);
            txtRoomNo.TabIndex = 1;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Location = new Point(26, 33);
            label.Name = "label";
            label.Size = new Size(76, 20);
            label.TabIndex = 0;
            label.Text = "Room No:";
            // 
            // labels
            // 
            labels.Controls.Add(Rooms);
            labels.Controls.Add(Students);
            labels.Controls.Add(Fees);
            labels.Dock = DockStyle.Fill;
            labels.Location = new Point(0, 0);
            labels.Name = "labels";
            labels.SelectedIndex = 0;
            labels.Size = new Size(882, 553);
            labels.TabIndex = 0;
            // 
            // MainMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 553);
            Controls.Add(labels);
            Name = "MainMenu";
            Text = "MainMenu";
            Load += MainMenu_Load;
            Fees.ResumeLayout(false);
            Fees.PerformLayout();
            Students.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            Rooms.ResumeLayout(false);
            Rooms.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRooms).EndInit();
            grpAddRoom.ResumeLayout(false);
            grpAddRoom.PerformLayout();
            labels.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabPage Fees;
        private TabPage Students;
        private GroupBox groupBox3;
        private TextBox txtSearchId;
        private Label lblSearchId;
        private Button btnRemove;
        private Button btnPayFee;
        private Button btnAllocate;
        private ComboBox cmbRoom;
        private Button btnSearch;
        private Label label6;
        private DataGridView dgvStudents;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
        private DataGridViewTextBoxColumn Column10;
        private DataGridViewTextBoxColumn Column11;
        private GroupBox groupBox2;
        private Button btnAddStudent;
        private TextBox txtPhone;
        private TextBox txtAge;
        private Label lblPhone;
        private Label lblAge;
        private TextBox txtName;
        private Label lblName;
        private TabPage Rooms;
        private Label lblHighest;
        private Label lblRoomSummary;
        private DataGridView dgvRooms;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private GroupBox grpAddRoom;
        private Button btnAddRoom;
        private TextBox txtRent;
        private TextBox txtCapacity;
        private Label label5;
        private Label label3;
        private TextBox txtRoomNo;
        private Label label;
        private TabControl labels;
        private Label lblTotalFees;
        private Label lblPaidUnpaid;
        private ListBox lstUnpaid;
        private ListBox lstPaid;
        private Button btnNewMonth;
    }
}