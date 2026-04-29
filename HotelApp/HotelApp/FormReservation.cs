using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace HotelApp
{
    public class FormReservation : BaseHotelForm
    {
        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;

        public FormReservation()
        {
            Text = "Reservations";
            BackColor = Color.FromArgb(238, 242, 250);

            var btnAdd = CreateBtn("➕  เพิ่มการจอง", Color.FromArgb(34, 130, 80), 135);
            var btnEdit = CreateBtn("✏️  แก้ไข", Color.FromArgb(44, 90, 170));
            var btnDel = CreateBtn("🗑️  ลบ", Color.FromArgb(180, 50, 50));

            dgv = CreateDataGrid();
            txtSearch = new TextBox();
            txtSearch.TextChanged += (s, e) => FilterGrid(dgv, txtSearch.Text);
            Controls.Add(dgv);
            Controls.Add(CreateActionBar(btnAdd, btnEdit, btnDel));
            Controls.Add(CreateHeaderPanel("📅  Reservations — การจอง", txtSearch));

            btnAdd.Click += (s, e) => { if (new ReservationDialog().ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                string id = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
                if (new ReservationDialog(id).ShowDialog() == DialogResult.OK) LoadData();
            };
            btnDel.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                string id = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
                if (MessageBox.Show($"ลบการจอง {id} ใช่ไหม?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        using var conn = new MySqlConnection(DBConfig.ConnectionString);
                        conn.Open();
                        var cmd = new MySqlCommand("DELETE FROM reservation WHERE ResID=@id", conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        LoadData();
                    }
                    catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                }
            };
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                var sql = @"SELECT r.ResID AS 'รหัสการจอง',
                    CONCAT(g.FirstName,' ',g.LastName) AS 'ลูกค้า',
                    r.RoomID AS 'ห้อง',
                    r.CheckInDate AS 'เช็คอิน',
                    r.CheckOutDate AS 'เช็คเอาต์',
                    r.ResStatus AS 'สถานะ',
                    s.FirstName AS 'พนักงาน'
                    FROM reservation r
                    LEFT JOIN guest g ON r.GuestID = g.GuestID
                    LEFT JOIN staff s ON r.StaffID = s.StaffID
                    ORDER BY r.CheckInDate DESC";
                var dt = new DataTable();
                new MySqlDataAdapter(sql, conn).Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }

    public class ReservationDialog : Form
    {
        private TextBox txtResID = null!;
        private ComboBox cboGuest = null!, cboRoom = null!, cboStaff = null!, cboStatus = null!;
        private DateTimePicker dtpCheckIn = null!, dtpCheckOut = null!;
        private readonly string? _editId;

        public ReservationDialog(string? resId = null)
        {
            _editId = resId;
            Text = resId == null ? "เพิ่มการจอง" : "แก้ไขการจอง";
            Size = new Size(460, 440);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            BackColor = Color.WhiteSmoke;

            int lx = 30, cx = 170, w = 240;

            void Lbl(string t, int y) => Controls.Add(new Label { Text = t, Location = new Point(lx, y + 3), AutoSize = true });

            txtResID = new TextBox { Location = new Point(cx, 25), Size = new Size(w, 23), ReadOnly = resId != null };
            cboGuest = new ComboBox { Location = new Point(cx, 65), Size = new Size(w, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            cboRoom = new ComboBox { Location = new Point(cx, 105), Size = new Size(w, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            dtpCheckIn = new DateTimePicker { Location = new Point(cx, 145), Size = new Size(w, 23), Format = DateTimePickerFormat.Short };
            dtpCheckOut = new DateTimePicker { Location = new Point(cx, 185), Size = new Size(w, 23), Format = DateTimePickerFormat.Short };
            cboStatus = new ComboBox { Location = new Point(cx, 225), Size = new Size(w, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            cboStaff = new ComboBox { Location = new Point(cx, 265), Size = new Size(w, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            cboStatus.Items.AddRange(new[] { "Pending", "Confirmed", "CheckedIn", "CheckedOut", "Cancelled" });

            Lbl("รหัสการจอง", 25); Lbl("ลูกค้า", 65); Lbl("ห้องพัก", 105);
            Lbl("เช็คอิน", 145); Lbl("เช็คเอาต์", 185); Lbl("สถานะ", 225); Lbl("พนักงาน", 265);

            Controls.AddRange(new Control[] { txtResID, cboGuest, cboRoom, dtpCheckIn, dtpCheckOut, cboStatus, cboStaff });

            LoadDropdowns();
            if (resId != null) FillData(resId);

            var btnSave = new Button { Text = "💾  บันทึก", Location = new Point(170, 350), Size = new Size(100, 32), BackColor = Color.FromArgb(44, 90, 170), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;
            var btnCancel = new Button { Text = "ยกเลิก", Location = new Point(278, 350), Size = new Size(90, 32), FlatStyle = FlatStyle.Flat };
            btnSave.Click += Save;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.AddRange(new Control[] { btnSave, btnCancel });
        }

        private void LoadDropdowns()
        {
            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();

                var dtG = new DataTable();
                new MySqlDataAdapter("SELECT GuestID, CONCAT(FirstName,' ',LastName) AS Name FROM guest", conn).Fill(dtG);
                cboGuest.DataSource = dtG; cboGuest.DisplayMember = "Name"; cboGuest.ValueMember = "GuestID";

                var dtR = new DataTable();
                new MySqlDataAdapter("SELECT r.RoomID, CONCAT(r.RoomID,' - ',rt.TypeName) AS Name FROM room r JOIN roomtype rt ON r.TypeID=rt.TypeID WHERE r.Status='Available'", conn).Fill(dtR);
                cboRoom.DataSource = dtR; cboRoom.DisplayMember = "Name"; cboRoom.ValueMember = "RoomID";

                var dtS = new DataTable();
                new MySqlDataAdapter("SELECT StaffID, CONCAT(FirstName,' ',LastName) AS Name FROM staff WHERE IsActive=1", conn).Fill(dtS);
                cboStaff.DataSource = dtS; cboStaff.DisplayMember = "Name"; cboStaff.ValueMember = "StaffID";
            }
            catch { }
        }

        private void FillData(string id)
        {
            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM reservation WHERE ResID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                var r = cmd.ExecuteReader();
                if (!r.Read()) return;
                txtResID.Text = r["ResID"].ToString();
                cboGuest.SelectedValue = r["GuestID"].ToString()!;
                cboRoom.SelectedValue = r["RoomID"].ToString()!;
                dtpCheckIn.Value = Convert.ToDateTime(r["CheckInDate"]);
                dtpCheckOut.Value = Convert.ToDateTime(r["CheckOutDate"]);
                cboStatus.SelectedItem = r["ResStatus"].ToString();
                cboStaff.SelectedValue = r["StaffID"].ToString()!;
            }
            catch { }
        }

        private void Save(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtResID.Text))
            { MessageBox.Show("กรุณากรอกรหัสการจอง"); return; }

            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                string sql = _editId == null
                    ? "INSERT INTO reservation (ResID,GuestID,RoomID,CheckInDate,CheckOutDate,ResStatus,StaffID) VALUES (@id,@gid,@rid,@cin,@cout,@status,@sid)"
                    : "UPDATE reservation SET GuestID=@gid,RoomID=@rid,CheckInDate=@cin,CheckOutDate=@cout,ResStatus=@status,StaffID=@sid WHERE ResID=@id";
                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", txtResID.Text.Trim());
                cmd.Parameters.AddWithValue("@gid", cboGuest.SelectedValue);
                cmd.Parameters.AddWithValue("@rid", cboRoom.SelectedValue);
                cmd.Parameters.AddWithValue("@cin", dtpCheckIn.Value.Date);
                cmd.Parameters.AddWithValue("@cout", dtpCheckOut.Value.Date);
                cmd.Parameters.AddWithValue("@status", cboStatus.SelectedItem ?? "Pending");
                cmd.Parameters.AddWithValue("@sid", cboStaff.SelectedValue);
                cmd.ExecuteNonQuery();
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }
}
