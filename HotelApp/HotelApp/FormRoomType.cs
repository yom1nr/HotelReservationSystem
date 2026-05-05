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
            BackColor = AppTheme.BgMain;

            var btnAdd = CreateBtn("  Add Type", AppTheme.Success, 130);
            var btnEdit = CreateBtn("  Edit", AppTheme.Primary);
            var btnDel = CreateBtn("  Delete", AppTheme.Danger);

            dgv = CreateDataGrid();
            txtSearch = new TextBox();
            txtSearch.TextChanged += (s, e) => FilterGrid(dgv, txtSearch.Text);
            Controls.Add(dgv);
            Controls.Add(CreateActionBar(btnAdd, btnEdit, btnDel));
            Controls.Add(CreateHeaderPanel("Room Types", txtSearch));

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
            AppTheme.StyleDialog(this, id == null ? "Add Room Type" : "Edit Room Type", 440, 340);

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

            var btnSave = AppTheme.CreateButton("  Save", AppTheme.Primary, AppTheme.TextOnPrimary, 100, 34);
            btnSave.Location = new Point(160, 230);
            var btnCancel = AppTheme.CreateOutlineButton("Cancel", AppTheme.TextSecondary, 90, 34);
            btnCancel.Location = new Point(268, 230);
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
