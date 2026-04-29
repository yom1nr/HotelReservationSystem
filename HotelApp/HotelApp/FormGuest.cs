using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace HotelApp
{
    public partial class FormGuest : BaseHotelForm
    {
        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;

        public FormGuest()
        {
            Text = "Guests";
            BackColor = Color.FromArgb(238, 242, 250);

            var btnAdd = CreateBtn("➕  เพิ่มลูกค้า", Color.FromArgb(34, 130, 80), 130);
            var btnEdit = CreateBtn("✏️  แก้ไข", Color.FromArgb(44, 90, 170));
            var btnDel = CreateBtn("🗑️  ลบ", Color.FromArgb(180, 50, 50));

            dgv = CreateDataGrid();
            txtSearch = new TextBox();
            txtSearch.TextChanged += (s, e) => FilterGrid(dgv, txtSearch.Text);

            Controls.Add(dgv);
            Controls.Add(CreateActionBar(btnAdd, btnEdit, btnDel));
            Controls.Add(CreateHeaderPanel("👥  Guests — จัดการลูกค้า", txtSearch));

            btnAdd.Click += (s, e) => { if (new FormAddGuest().ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                string id = dgv.CurrentRow.Cells["GuestID"].Value?.ToString() ?? "";
                if (new FormAddGuest(id).ShowDialog() == DialogResult.OK) LoadData();
            };
            btnDel.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                string id = dgv.CurrentRow.Cells["GuestID"].Value?.ToString() ?? "";
                string name = $"{dgv.CurrentRow.Cells["ชื่อ"].Value} {dgv.CurrentRow.Cells["นามสกุล"].Value}";
                if (MessageBox.Show($"ลบลูกค้า '{name}' ใช่ไหม?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        using var conn = new MySqlConnection(DBConfig.ConnectionString);
                        conn.Open();
                        var cmd = new MySqlCommand("DELETE FROM guest WHERE GuestID=@id", conn);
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
                var sql = "SELECT GuestID, FirstName AS 'ชื่อ', LastName AS 'นามสกุล', Phone AS 'เบอร์โทร', Email AS 'อีเมล', IF(ConsentAccepted=1,'✅','❌') AS 'PDPA' FROM guest";
                var dt = new DataTable();
                new MySqlDataAdapter(sql, conn).Fill(dt);
                dgv.DataSource = dt;
                if (dgv.Columns["GuestID"] != null) dgv.Columns["GuestID"].Visible = false;
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }
}