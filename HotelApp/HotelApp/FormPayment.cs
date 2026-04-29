using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace HotelApp
{
    public class FormPayment : BaseHotelForm
    {
        private DataGridView dgv = null!;
        private TextBox txtSearch = null!;

        public FormPayment()
        {
            Text = "Payments";
            BackColor = Color.FromArgb(238, 242, 250);

            var btnAdd = CreateBtn("➕  บันทึกชำระ", Color.FromArgb(34, 130, 80), 135);
            var btnEdit = CreateBtn("✏️  แก้ไข", Color.FromArgb(44, 90, 170));
            var btnDel = CreateBtn("🗑️  ลบ", Color.FromArgb(180, 50, 50));

            dgv = CreateDataGrid();
            txtSearch = new TextBox();
            txtSearch.TextChanged += (s, e) => FilterGrid(dgv, txtSearch.Text);
            Controls.Add(dgv);
            Controls.Add(CreateActionBar(btnAdd, btnEdit, btnDel));
            Controls.Add(CreateHeaderPanel("💳  Payments — การชำระเงิน", txtSearch));

            btnAdd.Click += (s, e) => { if (new PaymentDialog().ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                string id = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
                if (new PaymentDialog(id).ShowDialog() == DialogResult.OK) LoadData();
            };
            btnDel.Click += (s, e) =>
            {
                if (dgv.CurrentRow == null) return;
                string id = dgv.CurrentRow.Cells[0].Value?.ToString() ?? "";
                if (MessageBox.Show($"ลบรายการชำระ {id} ใช่ไหม?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        using var conn = new MySqlConnection(DBConfig.ConnectionString);
                        conn.Open();
                        var cmd = new MySqlCommand("DELETE FROM payment WHERE PaymentID=@id", conn);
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
                var sql = @"SELECT p.PaymentID AS 'รหัสชำระ',
                    p.ResID AS 'รหัสการจอง',
                    CONCAT(g.FirstName,' ',g.LastName) AS 'ลูกค้า',
                    p.Amount AS 'จำนวน (฿)',
                    p.PaymentMethod AS 'วิธีชำระ',
                    p.PaymentStatus AS 'สถานะ',
                    p.PaymentDate AS 'วันที่'
                    FROM payment p
                    LEFT JOIN reservation r ON p.ResID = r.ResID
                    LEFT JOIN guest g ON r.GuestID = g.GuestID
                    ORDER BY p.PaymentDate DESC";
                var dt = new DataTable();
                new MySqlDataAdapter(sql, conn).Fill(dt);
                dgv.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }

    public class PaymentDialog : Form
    {
        private TextBox txtPayID = null!, txtAmount = null!;
        private ComboBox cboRes = null!, cboMethod = null!, cboStatus = null!;
        private readonly string? _editId;

        public PaymentDialog(string? payId = null)
        {
            _editId = payId;
            Text = payId == null ? "บันทึกการชำระเงิน" : "แก้ไขการชำระเงิน";
            Size = new Size(430, 360);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            BackColor = Color.WhiteSmoke;

            int cx = 160, w = 220;
            void Lbl(string t, int y) => Controls.Add(new Label { Text = t, Location = new Point(25, y + 3), AutoSize = true });

            txtPayID = new TextBox { Location = new Point(cx, 25), Size = new Size(w, 23), ReadOnly = payId != null };
            cboRes = new ComboBox { Location = new Point(cx, 65), Size = new Size(w, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            txtAmount = new TextBox { Location = new Point(cx, 105), Size = new Size(w, 23) };
            cboMethod = new ComboBox { Location = new Point(cx, 145), Size = new Size(w, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            cboStatus = new ComboBox { Location = new Point(cx, 185), Size = new Size(w, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            cboMethod.Items.AddRange(new[] { "Cash", "Credit Card", "PromptPay", "Bank Transfer" });
            cboStatus.Items.AddRange(new[] { "Pending", "Paid", "Refunded", "Failed" });

            Lbl("รหัสชำระ", 25); Lbl("การจอง (ResID)", 65); Lbl("จำนวนเงิน (฿)", 105);
            Lbl("วิธีชำระ", 145); Lbl("สถานะ", 185);

            Controls.AddRange(new Control[] { txtPayID, cboRes, txtAmount, cboMethod, cboStatus });
            LoadReservations();
            if (payId != null) FillData(payId);

            var btnSave = new Button { Text = "💾  บันทึก", Location = new Point(cx, 250), Size = new Size(100, 32), BackColor = Color.FromArgb(44, 90, 170), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;
            var btnCancel = new Button { Text = "ยกเลิก", Location = new Point(268, 250), Size = new Size(80, 32), FlatStyle = FlatStyle.Flat };
            btnSave.Click += Save;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.AddRange(new Control[] { btnSave, btnCancel });
        }

        private void LoadReservations()
        {
            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                var dt = new DataTable();
                new MySqlDataAdapter("SELECT ResID FROM reservation ORDER BY ResID", conn).Fill(dt);
                cboRes.DataSource = dt;
                cboRes.DisplayMember = "ResID";
                cboRes.ValueMember = "ResID";
            }
            catch { }
        }

        private void FillData(string id)
        {
            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                var cmd = new MySqlCommand("SELECT * FROM payment WHERE PaymentID=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);
                var r = cmd.ExecuteReader();
                if (!r.Read()) return;
                txtPayID.Text = r["PaymentID"].ToString();
                cboRes.SelectedValue = r["ResID"].ToString()!;
                txtAmount.Text = r["Amount"].ToString();
                cboMethod.SelectedItem = r["PaymentMethod"].ToString();
                cboStatus.SelectedItem = r["PaymentStatus"].ToString();
            }
            catch { }
        }

        private void Save(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPayID.Text) || !decimal.TryParse(txtAmount.Text, out decimal amt))
            { MessageBox.Show("กรุณากรอกข้อมูลให้ครบและจำนวนเงินถูกต้อง"); return; }

            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                string sql = _editId == null
                    ? "INSERT INTO payment (PaymentID,ResID,Amount,PaymentMethod,PaymentStatus) VALUES (@id,@res,@amt,@method,@status)"
                    : "UPDATE payment SET ResID=@res,Amount=@amt,PaymentMethod=@method,PaymentStatus=@status WHERE PaymentID=@id";
                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", txtPayID.Text.Trim());
                cmd.Parameters.AddWithValue("@res", cboRes.SelectedValue);
                cmd.Parameters.AddWithValue("@amt", amt);
                cmd.Parameters.AddWithValue("@method", cboMethod.SelectedItem ?? "Cash");
                cmd.Parameters.AddWithValue("@status", cboStatus.SelectedItem ?? "Pending");
                cmd.ExecuteNonQuery();
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }
    }
}
