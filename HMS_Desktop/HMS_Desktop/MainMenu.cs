using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace HMS_Desktop
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();

            // Buttons ko code se jodna (-= pehle isliye ke double na ho)
            btnAddRoom.Click -= btnAddRoom_Click;
            btnAddRoom.Click += btnAddRoom_Click;
            btnAddStudent.Click -= btnAddStudent_Click;
            btnAddStudent.Click += btnAddStudent_Click;
            btnAllocate.Click -= btnAllocate_Click;
            btnAllocate.Click += btnAllocate_Click;
            btnPayFee.Click -= btnPayFee_Click;
            btnPayFee.Click += btnPayFee_Click;
            btnRemove.Click -= btnRemove_Click;
            btnRemove.Click += btnRemove_Click;
            btnSearch.Click -= btnSearch_Click;
            btnSearch.Click += btnSearch_Click;
            btnNewMonth.Click -= btnNewMonth_Click;
            btnNewMonth.Click += btnNewMonth_Click;
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
            RoomRepository.LoadFromFile();
            StudentRepository.LoadFromFile();
            RefreshAll();
        }

        // ================= REFRESH FUNCTIONS =================
        private void RefreshAll()
        {
            RefreshRooms();
            RefreshStudents();
            RefreshFees();
            FillRoomCombo();
        }

        private void RefreshRooms()
        {
            dgvRooms.Rows.Clear();
            List<Room> rooms = RoomService.GetAllRooms();

            for (int i = 0; i < rooms.Count; i++)
            {
                Room r = rooms[i];
                dgvRooms.Rows.Add(r.roomNo, r.capacity, r.occupied, r.GetSeatsLeft(), r.rent);
            }

            int totalSeats = RoomService.GetTotalSeats();
            int allocated = RoomService.GetSeatsAllocated();

            lblRoomSummary.Text = "Total rooms: " + rooms.Count
                + "    Total seats: " + totalSeats
                + "    Seats allocated: " + allocated
                + "    Seats free: " + (totalSeats - allocated)
                + "    Rooms in use: " + RoomService.GetRoomsInUse().Count;

            Room best = RoomService.GetHighestRentRoom();
            if (best == null)
                lblHighest.Text = "Highest rent room: -";
            else
                lblHighest.Text = "Highest rent room: Room " + best.roomNo + " (Rent: " + best.rent + ")";
        }

        private void RefreshStudents()
        {
            dgvStudents.Rows.Clear();
            List<Student> list = StudentService.GetAllStudents();

            for (int i = 0; i < list.Count; i++)
            {
                Student s = list[i];
                string room = s.HasRoom() ? "Room " + s.roomNo : "Not allocated";
                string fee = s.feePaid ? "Paid" : "Unpaid";
                dgvStudents.Rows.Add(s.id, s.name, s.age, s.phone, room, fee);
            }
        }

        private void RefreshFees()
        {
            lstPaid.Items.Clear();
            lstUnpaid.Items.Clear();

            List<Student> paid = StudentService.GetPaidStudents();
            List<Student> unpaid = StudentService.GetUnpaidStudents();

            for (int i = 0; i < paid.Count; i++)
            {
                lstPaid.Items.Add("ID " + paid[i].id + " | " + paid[i].name + " | Room " + paid[i].roomNo);
            }
            for (int i = 0; i < unpaid.Count; i++)
            {
                lstUnpaid.Items.Add("ID " + unpaid[i].id + " | " + unpaid[i].name + " | Room " + unpaid[i].roomNo);
            }

            lblTotalFees.Text = "Total fees collected (all time): " + StudentService.GetTotalFeesReceived();
            lblPaidUnpaid.Text = "Paid this month: " + paid.Count + "    Unpaid this month: " + unpaid.Count;
        }

        private void FillRoomCombo()
        {
            cmbRoom.Items.Clear();
            List<Room> available = RoomService.GetAvailableRooms();

            for (int i = 0; i < available.Count; i++)
            {
                cmbRoom.Items.Add(available[i].roomNo);
            }

            if (cmbRoom.Items.Count > 0)
                cmbRoom.SelectedIndex = 0;
        }

        private int GetSelectedStudentId()
        {
            if (dgvStudents.CurrentRow == null)
                return -1;
            return Convert.ToInt32(dgvStudents.CurrentRow.Cells[0].Value);
        }

        // ================= ROOMS TAB =================
        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            int roomNo, capacity;
            float rent;

            if (!int.TryParse(txtRoomNo.Text.Trim(), out roomNo) ||
                !int.TryParse(txtCapacity.Text.Trim(), out capacity) ||
                !float.TryParse(txtRent.Text.Trim(), out rent))
            {
                MessageBox.Show("Room No, Capacity aur Rent mein sirf numbers likho.");
                return;
            }

            string result = RoomService.AddRoom(roomNo, capacity, rent);

            if (result == "OK")
            {
                MessageBox.Show("Room added!");
                txtRoomNo.Clear();
                txtCapacity.Clear();
                txtRent.Clear();
                RefreshAll();
            }
            else
            {
                MessageBox.Show(result);
            }
        }

        // ================= STUDENTS TAB =================
        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            int age;

            if (!int.TryParse(txtAge.Text.Trim(), out age))
            {
                MessageBox.Show("Age mein sirf number likho.");
                return;
            }

            string result = StudentService.CheckStudent(name, age, phone);
            if (result != "OK")
            {
                MessageBox.Show(result);
                return;
            }

            Student s = StudentService.AddStudent(name, age, phone);
            MessageBox.Show("Student added. ID = " + s.id);
            txtName.Clear();
            txtAge.Clear();
            txtPhone.Clear();
            RefreshAll();
        }

        private void btnAllocate_Click(object sender, EventArgs e)
        {
            int id = GetSelectedStudentId();
            if (id == -1)
            {
                MessageBox.Show("Pehle table se student select karo.");
                return;
            }
            if (cmbRoom.SelectedItem == null)
            {
                MessageBox.Show("Koi room available nahi hai.");
                return;
            }

            int roomNo = (int)cmbRoom.SelectedItem;
            string result = StudentService.AllocateRoom(id, roomNo);

            MessageBox.Show(result == "OK" ? "Room allocated!" : result);
            RefreshAll();
        }

        private void btnPayFee_Click(object sender, EventArgs e)
        {
            int id = GetSelectedStudentId();
            if (id == -1)
            {
                MessageBox.Show("Pehle table se student select karo.");
                return;
            }

            string result = StudentService.PayFee(id);
            MessageBox.Show(result == "OK" ? "Fee paid!" : result);
            RefreshAll();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int id = GetSelectedStudentId();
            if (id == -1)
            {
                MessageBox.Show("Pehle table se student select karo.");
                return;
            }

            DialogResult answer = MessageBox.Show("Kya aap is student ko remove karna chahte ho?",
                "Confirm", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
                return;

            string result = StudentService.RemoveStudent(id);
            if (result != "OK")
                MessageBox.Show(result);
            RefreshAll();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtSearchId.Text.Trim(), out id))
            {
                MessageBox.Show("ID mein sirf number likho.");
                return;
            }

            for (int i = 0; i < dgvStudents.Rows.Count; i++)
            {
                if (Convert.ToInt32(dgvStudents.Rows[i].Cells[0].Value) == id)
                {
                    dgvStudents.ClearSelection();
                    dgvStudents.Rows[i].Selected = true;
                    dgvStudents.CurrentCell = dgvStudents.Rows[i].Cells[0];
                    return;
                }
            }
            MessageBox.Show("Student not found.");
        }

        // ================= FEES TAB =================
        private void btnNewMonth_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Naya mahina shuru karna hai? Sab ki fee reset ho jayegi.",
                "Confirm", MessageBoxButtons.YesNo);
            if (answer != DialogResult.Yes)
                return;

            StudentService.StartNewMonth();
            RefreshAll();
        }

        // ================= DESIGNER KE KHALI METHODS (inhe rehne do) =================
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void groupBox3_Enter(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void Rooms_Click(object sender, EventArgs e) { }
        private void Students_Click(object sender, EventArgs e) { }
        private void lblHighest_Click(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void txtAge_Click(object sender, EventArgs e) { }
        private void btnAddRoom_Click_1(object sender, EventArgs e) { }
    }
}