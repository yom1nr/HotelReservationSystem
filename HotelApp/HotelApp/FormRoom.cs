using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace HotelApp
{
    // ── Main list form ────────────────────────────────────────────────────────
    public class FormRoom : BaseHotelForm
    {
        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;

        public FormRoom()
        {
            Text = "Rooms";
            BackColor = AppTheme.BgMain;

            var btnAdd = CreateBtn("  Add Room", AppTheme.Success);
            var btnEdit = CreateBtn("  Edit", AppTheme.Primary);
            var btnDel = CreateBtn("  Delete", AppTheme.Danger);

            dgv = CreateDataGrid();
            dgv.CellFormatting += Dgv_CellFormatting;
            txtSearch = new TextBox();
            txtSearch.TextChanged += (s, e) => FilterGrid(dgv, txtSearch.Text);

            Controls.Add(dgv);
            Controls.Add(CreateActionBar(btnAdd, btnEdit, btnDel));
            Controls.Add(CreateHeaderPanel("Rooms", txtSearch));

            btnAdd.Click += (s, e) => { if (new RoomDialog().ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                string id = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
                if (new RoomDialog(id).ShowDialog() == DialogResult.OK) LoadData();
            };
            btnDel.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                string id = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
                if (MessageBox.Show($"ลบห้อง {id} ใช่ไหม?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    Execute($"DELETE FROM room WHERE RoomID=@id", new[] { ("@id", (object)id) });
                    LoadData();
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
                var sql = "SELECT r.RoomID AS 'รหัสห้อง', r.Status AS 'สถานะ', rt.TypeName AS 'ประเภท', rt.PricePerNight AS 'ราคา/คืน' FROM room r LEFT JOIN roomtype rt ON r.TypeID = rt.TypeID ORDER BY r.RoomID";
                var dt = new DataTable();
                new MySqlDataAdapter(sql, conn).Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void Dgv_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgv.Columns[e.ColumnIndex].HeaderText == "สถานะ" && e.Value != null)
            {
                e.CellStyle.ForeColor = e.Value.ToString() switch
                {
                    "Available" => AppTheme.Success,
                    "Occupied" => AppTheme.Danger,
                    "Maintenance" => AppTheme.Warning,
                    _ => AppTheme.TextPrimary
                };
                e.CellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            }
        }

        private static void Execute(string sql, (string, object)[] pars)
        {
            using var conn = new MySqlConnection(DBConfig.ConnectionString);
            conn.Open();
            var cmd = new MySqlCommand(sql, conn);
            foreach (var (k, v) in pars) cmd.Parameters.AddWithValue(k, v);
            cmd.ExecuteNonQuery();
        }
    }

    // ── Add / Edit dialog ─────────────────────────────────────────────────────
    public class RoomDialog : Form
    {
        private TextBox txtRoomID = null!;
        private ComboBox cboStatus = null!, cboType = null!;
        private readonly string? _editId;

        public RoomDialog(string? roomId = null)
        {
            _editId = roomId;
            AppTheme.StyleDialog(this, roomId == null ? "Add Room" : "Edit Room", 440, 340);

            var lblId = new Label { Text = "รหัสห้อง", Location = new Point(30, 30), AutoSize = true };
            txtRoomID = new TextBox { Location = new Point(150, 27), Size = new Size(180, 23), ReadOnly = roomId != null };

            var lblStatus = new Label { Text = "สถานะ", Location = new Point(30, 75), AutoSize = true };
            cboStatus = new ComboBox { Location = new Point(150, 72), Size = new Size(180, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            cboStatus.Items.AddRange(new[] { "Available", "Occupied", "Maintenance" });

            var lblType = new Label { Text = "ประเภทห้อง", Location = new Point(30, 120), AutoSize = true };
            cboType = new ComboBox { Location = new Point(150, 117), Size = new Size(180, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            LoadRoomTypes();
            if (roomId != null) FillData(roomId);

            var btnSave = AppTheme.CreateButton("  Save", AppTheme.Primary, AppTheme.TextOnPrimary, 100, 34);
            btnSave.Location = new Point(160, 220);
            var btnCancel = AppTheme.CreateOutlineButton("Cancel", AppTheme.TextSecondary, 90, 34);
            btnCancel.Location = new Point(268, 220);
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnSave.Click += Save;

            Controls.AddRange(new Control[] { lblId, txtRoomID, lblStatus, cboStatus, lblType, cboType, btnSave, btnCancel });
        }

        private void LoadRoomTypes()
        {
            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                var dt = new DataTable();
                new MySqlDataAdapter("SELECT TypeID, TypeName FROM roomtype", conn).Fill(dt);
                cboType.DataSource = dt;
                cboType.DisplayMember = "TypeName";
                cboType.ValueMember = "TypeID";
            }
            catch { }
        }

        private void FillData(string id)
        {
            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM room WHERE RoomID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    txtRoomID.Text = r["RoomID"].ToString();
                    cboStatus.SelectedItem = r["Status"].ToString();
                    cboType.SelectedValue = r["TypeID"].ToString()!;
                }
            }
            catch { }
        }

        private void Save(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoomID.Text) || cboStatus.SelectedIndex < 0 || cboType.SelectedIndex < 0)
            { MessageBox.Show("กรุณากรอกข้อมูลให้ครบ"); return; }

            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                string sql = _editId == null
                    ? "INSERT INTO room (RoomID, Status, TypeID) VALUES (@id, @status, @type)"
                    : "UPDATE room SET Status=@status, TypeID=@type WHERE RoomID=@id";
                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", txtRoomID.Text.Trim());
                cmd.Parameters.AddWithValue("@status", cboStatus.SelectedItem);
                cmd.Parameters.AddWithValue("@type", cboType.SelectedValue);
                cmd.ExecuteNonQuery();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }
}
