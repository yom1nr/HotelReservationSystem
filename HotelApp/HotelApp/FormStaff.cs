using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace HotelApp
{
    public class FormStaff : BaseHotelForm
    {
        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;

        public FormStaff()
        {
            Text = "Staff";
            BackColor = Color.FromArgb(238, 242, 250);

            var btnAdd = CreateBtn("➕  เพิ่มพนักงาน", Color.FromArgb(34, 130, 80), 140);
            var btnEdit = CreateBtn("✏️  แก้ไข", Color.FromArgb(44, 90, 170));
            var btnToggle = CreateBtn("🔄  เปิด/ปิด", Color.FromArgb(140, 100, 20), 110);
            var btnDel = CreateBtn("🗑️  ลบ", Color.FromArgb(180, 50, 50));

            dgv = CreateDataGrid();
            txtSearch = new TextBox();
            txtSearch.TextChanged += (s, e) => FilterGrid(dgv, txtSearch.Text);
            Controls.Add(dgv);
            Controls.Add(CreateActionBar(btnAdd, btnEdit, btnToggle, btnDel));
            Controls.Add(CreateHeaderPanel("👔  Staff — จัดการพนักงาน", txtSearch));

            btnAdd.Click += (s, e) => { if (new StaffDialog().ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                string id = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
                if (new StaffDialog(id).ShowDialog() == DialogResult.OK) LoadData();
            };
            btnToggle.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                string id = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
                try
                {
                    using var conn = new MySqlConnection(DBConfig.ConnectionString);
                    conn.Open();
                    var cmd = new MySqlCommand("UPDATE staff SET IsActive = NOT IsActive WHERE StaffID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    LoadData();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };
            btnDel.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                string id = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
                if (MessageBox.Show($"ลบพนักงาน {id} ใช่ไหม?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        using var conn = new MySqlConnection(DBConfig.ConnectionString);
                        conn.Open();
                        var cmd = new MySqlCommand("DELETE FROM staff WHERE StaffID=@id", conn);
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
                var sql = @"SELECT s.StaffID AS 'รหัส', s.FirstName AS 'ชื่อ', s.LastName AS 'นามสกุล',
                    r.RoleName AS 'ตำแหน่ง',
                    IF(s.IsActive=1,'✅ ใช้งาน','❌ ปิด') AS 'สถานะ'
                    FROM staff s LEFT JOIN role r ON s.RoleID = r.RoleID";
                var dt = new DataTable();
                new MySqlDataAdapter(sql, conn).Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }

    public class StaffDialog : Form
    {
        private TextBox txtId = null!, txtFirst = null!, txtLast = null!, txtPass = null!;
        private ComboBox cboRole = null!;
        private readonly string? _editId;

        public StaffDialog(string? id = null)
        {
            _editId = id;
            Text = id == null ? "เพิ่มพนักงาน" : "แก้ไขพนักงาน";
            Size = new Size(420, 360);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            BackColor = Color.WhiteSmoke;

            int cx = 155, w = 215;
            void Lbl(string t, int y) => Controls.Add(new Label { Text = t, Location = new Point(25, y + 3), AutoSize = true });

            txtId = new TextBox { Location = new Point(cx, 25), Size = new Size(w, 23), ReadOnly = id != null };
            txtFirst = new TextBox { Location = new Point(cx, 65), Size = new Size(w, 23) };
            txtLast = new TextBox { Location = new Point(cx, 105), Size = new Size(w, 23) };
            txtPass = new TextBox { Location = new Point(cx, 145), Size = new Size(w, 23), PasswordChar = '●' };
            cboRole = new ComboBox { Location = new Point(cx, 185), Size = new Size(w, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            Lbl("รหัสพนักงาน", 25); Lbl("ชื่อ", 65); Lbl("นามสกุล", 105);
            Lbl(id == null ? "รหัสผ่าน" : "รหัสผ่านใหม่ (เว้นได้)", 145); Lbl("ตำแหน่ง", 185);

            Controls.AddRange(new Control[] { txtId, txtFirst, txtLast, txtPass, cboRole });

            LoadRoles();
            if (id != null) FillData(id);

            var btnSave = new Button { Text = "💾  บันทึก", Location = new Point(cx, 265), Size = new Size(100, 32), BackColor = Color.FromArgb(44, 90, 170), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;
            var btnCancel = new Button { Text = "ยกเลิก", Location = new Point(263, 265), Size = new Size(80, 32), FlatStyle = FlatStyle.Flat };
            btnSave.Click += Save;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.AddRange(new Control[] { btnSave, btnCancel });
        }

        private void LoadRoles()
        {
            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                var dt = new DataTable();
                new MySqlDataAdapter("SELECT RoleID, RoleName FROM role", conn).Fill(dt);
                cboRole.DataSource = dt;
                cboRole.DisplayMember = "RoleName";
                cboRole.ValueMember = "RoleID";
            }
            catch { }
        }

        private void FillData(string id)
        {
            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM staff WHERE StaffID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    txtId.Text = r["StaffID"].ToString();
                    txtFirst.Text = r["FirstName"].ToString();
                    txtLast.Text = r["LastName"].ToString();
                    cboRole.SelectedValue = r["RoleID"].ToString()!;
                }
            }
            catch { }
        }

        private void Save(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtFirst.Text))
            { MessageBox.Show("กรุณากรอกข้อมูลให้ครบ"); return; }

            if (_editId == null && string.IsNullOrWhiteSpace(txtPass.Text))
            { MessageBox.Show("กรุณากรอกรหัสผ่าน"); return; }

            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                MySqlCommand cmd;
                if (_editId == null)
                {
                    cmd = new MySqlCommand("INSERT INTO staff (StaffID,FirstName,LastName,PasswordHash,RoleID) VALUES (@id,@fn,@ln,@pw,@role)", conn);
                    cmd.Parameters.AddWithValue("@pw", txtPass.Text); // production: hash this
                }
                else if (!string.IsNullOrWhiteSpace(txtPass.Text))
                {
                    cmd = new MySqlCommand("UPDATE staff SET FirstName=@fn,LastName=@ln,PasswordHash=@pw,RoleID=@role WHERE StaffID=@id", conn);
                    cmd.Parameters.AddWithValue("@pw", txtPass.Text);
                }
                else
                {
                    cmd = new MySqlCommand("UPDATE staff SET FirstName=@fn,LastName=@ln,RoleID=@role WHERE StaffID=@id", conn);
                }
                cmd.Parameters.AddWithValue("@id", txtId.Text.Trim());
                cmd.Parameters.AddWithValue("@fn", txtFirst.Text.Trim());
                cmd.Parameters.AddWithValue("@ln", txtLast.Text.Trim());
                cmd.Parameters.AddWithValue("@role", cboRole.SelectedValue);
                cmd.ExecuteNonQuery();
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }
}
