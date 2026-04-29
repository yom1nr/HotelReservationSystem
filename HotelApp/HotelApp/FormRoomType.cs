using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace HotelApp
{
    public class FormRoomType : BaseHotelForm
    {
        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;

        public FormRoomType()
        {
            Text = "Room Types";
            BackColor = Color.FromArgb(238, 242, 250);

            var btnAdd = CreateBtn("➕  เพิ่มประเภท", Color.FromArgb(34, 130, 80), 135);
            var btnEdit = CreateBtn("✏️  แก้ไข", Color.FromArgb(44, 90, 170));
            var btnDel = CreateBtn("🗑️  ลบ", Color.FromArgb(180, 50, 50));

            dgv = CreateDataGrid();
            txtSearch = new TextBox();
            txtSearch.TextChanged += (s, e) => FilterGrid(dgv, txtSearch.Text);
            Controls.Add(dgv);
            Controls.Add(CreateActionBar(btnAdd, btnEdit, btnDel));
            Controls.Add(CreateHeaderPanel("🏷️  Room Types — ประเภทห้องพัก", txtSearch));

            btnAdd.Click += (s, e) => { if (new RoomTypeDialog().ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                string id = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
                if (new RoomTypeDialog(id).ShowDialog() == DialogResult.OK) LoadData();
            };
            btnDel.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                string id = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
                if (MessageBox.Show($"ลบประเภท {id} ใช่ไหม?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        using var conn = new MySqlConnection(DBConfig.ConnectionString);
                        conn.Open();
                        var cmd = new MySqlCommand("DELETE FROM roomtype WHERE TypeID=@id", conn);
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
                new MySqlDataAdapter("SELECT TypeID AS 'รหัส', TypeName AS 'ชื่อประเภท', PricePerNight AS 'ราคา/คืน (฿)', Capacity AS 'ความจุ (คน)' FROM roomtype", conn).Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }

    public class RoomTypeDialog : Form
    {
        private TextBox txtId = null!, txtName = null!, txtPrice = null!, txtCap = null!;
        private readonly string? _editId;

        public RoomTypeDialog(string? id = null)
        {
            _editId = id;
            Text = id == null ? "เพิ่มประเภทห้อง" : "แก้ไขประเภทห้อง";
            Size = new Size(400, 320);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            BackColor = Color.WhiteSmoke;

            void AddRow(string label, TextBox txt, int y)
            {
                Controls.Add(new Label { Text = label, Location = new Point(30, y + 3), AutoSize = true });
                txt.Location = new Point(160, y); txt.Size = new Size(180, 23);
                Controls.Add(txt);
            }

            txtId = new TextBox { ReadOnly = id != null };
            txtName = new TextBox();
            txtPrice = new TextBox();
            txtCap = new TextBox();

            AddRow("รหัสประเภท", txtId, 30);
            AddRow("ชื่อประเภท", txtName, 75);
            AddRow("ราคา/คืน (฿)", txtPrice, 120);
            AddRow("ความจุ (คน)", txtCap, 165);

            if (id != null) FillData(id);

            var btnSave = new Button { Text = "💾  บันทึก", Location = new Point(160, 230), Size = new Size(90, 30), BackColor = Color.FromArgb(44, 90, 170), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;
            var btnCancel = new Button { Text = "ยกเลิก", Location = new Point(258, 230), Size = new Size(82, 30), FlatStyle = FlatStyle.Flat };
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
                var cmd = new MySqlCommand("SELECT * FROM roomtype WHERE TypeID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    txtId.Text = r["TypeID"].ToString();
                    txtName.Text = r["TypeName"].ToString();
                    txtPrice.Text = r["PricePerNight"].ToString();
                    txtCap.Text = r["Capacity"].ToString();
                }
            }
            catch { }
        }

        private void Save(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            { MessageBox.Show("กรุณากรอกข้อมูลให้ครบ"); return; }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || !int.TryParse(txtCap.Text, out int cap))
            { MessageBox.Show("ราคาและความจุต้องเป็นตัวเลข"); return; }

            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                string sql = _editId == null
                    ? "INSERT INTO roomtype (TypeID, TypeName, PricePerNight, Capacity) VALUES (@id, @name, @price, @cap)"
                    : "UPDATE roomtype SET TypeName=@name, PricePerNight=@price, Capacity=@cap WHERE TypeID=@id";
                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", txtId.Text.Trim());
                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@cap", cap);
                cmd.ExecuteNonQuery();
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }
}
