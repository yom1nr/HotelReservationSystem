using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace HotelApp
{
    public class FormService : BaseHotelForm
    {
        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;

        public FormService()
        {
            Text = "Services";
            BackColor = Color.FromArgb(238, 242, 250);

            var btnAdd = CreateBtn("➕  เพิ่มบริการ", Color.FromArgb(34, 130, 80), 130);
            var btnEdit = CreateBtn("✏️  แก้ไข", Color.FromArgb(44, 90, 170));
            var btnToggle = CreateBtn("🔄  เปิด/ปิด", Color.FromArgb(140, 100, 20), 110);
            var btnDel = CreateBtn("🗑️  ลบ", Color.FromArgb(180, 50, 50));

            dgv = CreateDataGrid();
            txtSearch = new TextBox();
            txtSearch.TextChanged += (s, e) => FilterGrid(dgv, txtSearch.Text);
            Controls.Add(dgv);
            Controls.Add(CreateActionBar(btnAdd, btnEdit, btnToggle, btnDel));
            Controls.Add(CreateHeaderPanel("🛎️  Services — บริการเสริม", txtSearch));

            btnAdd.Click += (s, e) => { if (new ServiceDialog().ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                string id = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
                if (new ServiceDialog(id).ShowDialog() == DialogResult.OK) LoadData();
            };
            btnToggle.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                string id = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
                try
                {
                    using var conn = new MySqlConnection(DBConfig.ConnectionString);
                    conn.Open();
                    var cmd = new MySqlCommand("UPDATE service SET IsActive = NOT IsActive WHERE ServiceID=@id", conn);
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
                if (MessageBox.Show($"ลบบริการ {id} ใช่ไหม?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        using var conn = new MySqlConnection(DBConfig.ConnectionString);
                        conn.Open();
                        var cmd = new MySqlCommand("DELETE FROM service WHERE ServiceID=@id", conn);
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
                var dt = new DataTable();
                new MySqlDataAdapter("SELECT ServiceID AS 'รหัสบริการ', ServiceName AS 'ชื่อบริการ', Price AS 'ราคา (฿)', IF(IsActive=1,'✅ เปิดใช้','❌ ปิด') AS 'สถานะ' FROM service", conn).Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }

    public class ServiceDialog : Form
    {
        private TextBox txtId = null!, txtName = null!, txtPrice = null!;
        private readonly string? _editId;

        public ServiceDialog(string? id = null)
        {
            _editId = id;
            Text = id == null ? "เพิ่มบริการ" : "แก้ไขบริการ";
            Size = new Size(380, 270);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            BackColor = Color.WhiteSmoke;

            txtId = new TextBox { Location = new Point(150, 25), Size = new Size(180, 23), ReadOnly = id != null };
            txtName = new TextBox { Location = new Point(150, 65), Size = new Size(180, 23) };
            txtPrice = new TextBox { Location = new Point(150, 105), Size = new Size(180, 23) };

            Controls.Add(new Label { Text = "รหัสบริการ", Location = new Point(25, 28), AutoSize = true });
            Controls.Add(new Label { Text = "ชื่อบริการ", Location = new Point(25, 68), AutoSize = true });
            Controls.Add(new Label { Text = "ราคา (฿)", Location = new Point(25, 108), AutoSize = true });
            Controls.AddRange(new Control[] { txtId, txtName, txtPrice });

            if (id != null) FillData(id);

            var btnSave = new Button { Text = "💾  บันทึก", Location = new Point(150, 170), Size = new Size(100, 32), BackColor = Color.FromArgb(44, 90, 170), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;
            var btnCancel = new Button { Text = "ยกเลิก", Location = new Point(258, 170), Size = new Size(75, 32), FlatStyle = FlatStyle.Flat };
            btnSave.Click += Save;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.AddRange(new Control[] { btnSave, btnCancel });
        }

        private void FillData(string id)
        {
            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM service WHERE ServiceID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                var r = cmd.ExecuteReader();
                if (r.Read()) { txtId.Text = r["ServiceID"].ToString(); txtName.Text = r["ServiceName"].ToString(); txtPrice.Text = r["Price"].ToString(); }
            }
            catch { }
        }

        private void Save(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtName.Text) || !decimal.TryParse(txtPrice.Text, out decimal price))
            { MessageBox.Show("กรุณากรอกข้อมูลให้ครบ"); return; }

            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                string sql = _editId == null
                    ? "INSERT INTO service (ServiceID, ServiceName, Price) VALUES (@id, @name, @price)"
                    : "UPDATE service SET ServiceName=@name, Price=@price WHERE ServiceID=@id";
                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", txtId.Text.Trim());
                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@price", price);
                cmd.ExecuteNonQuery();
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }
}
