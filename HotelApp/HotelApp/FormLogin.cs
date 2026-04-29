using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace HotelApp
{
    public class FormLogin : Form
    {
        private TextBox txtStaffID = null!;
        private TextBox txtPassword = null!;

        /// <summary>
        /// StaffID ของผู้ล็อกอินสำเร็จ
        /// </summary>
        public string LoggedInStaffID { get; private set; } = "";
        public string LoggedInName { get; private set; } = "";
        public string LoggedInRole { get; private set; } = "";

        public FormLogin()
        {
            Text = "Logic Grand Hotel — เข้าสู่ระบบ";
            Size = new Size(440, 380);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(28, 37, 65);

            // ── Title ──
            var lblTitle = new Label
            {
                Text = "🏨  Logic Grand Hotel",
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(72, 28)
            };

            var lblSubtitle = new Label
            {
                Text = "Hotel Management System",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(140, 165, 210),
                AutoSize = true,
                Location = new Point(120, 62)
            };

            // ── Input panel ──
            var pnlInput = new Panel
            {
                Location = new Point(50, 100),
                Size = new Size(330, 220),
                BackColor = Color.FromArgb(238, 242, 250)
            };

            var lblID = new Label { Text = "รหัสพนักงาน", Location = new Point(25, 25), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtStaffID = new TextBox { Location = new Point(25, 48), Size = new Size(280, 28), Font = new Font("Segoe UI", 11f) };

            var lblPW = new Label { Text = "รหัสผ่าน", Location = new Point(25, 85), AutoSize = true, Font = new Font("Segoe UI", 9.5f) };
            txtPassword = new TextBox { Location = new Point(25, 108), Size = new Size(280, 28), PasswordChar = '●', Font = new Font("Segoe UI", 11f) };

            var lblError = new Label
            {
                Text = "",
                Location = new Point(25, 145),
                Size = new Size(280, 20),
                ForeColor = Color.FromArgb(200, 50, 50),
                Font = new Font("Segoe UI", 8.5f)
            };

            var btnLogin = new Button
            {
                Text = "เข้าสู่ระบบ",
                Location = new Point(25, 170),
                Size = new Size(280, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(44, 90, 170),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;

            pnlInput.Controls.AddRange(new Control[] { lblID, txtStaffID, lblPW, txtPassword, lblError, btnLogin });

            Controls.AddRange(new Control[] { lblTitle, lblSubtitle, pnlInput });

            // ── Enter key → login ──
            AcceptButton = btnLogin;

            btnLogin.Click += (s, e) =>
            {
                lblError.Text = "";

                if (string.IsNullOrWhiteSpace(txtStaffID.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    lblError.Text = "⚠ กรุณากรอกรหัสพนักงานและรหัสผ่าน";
                    return;
                }

                try
                {
                    using var conn = new MySqlConnection(DBConfig.ConnectionString);
                    conn.Open();
                    var sql = @"SELECT s.StaffID, s.FirstName, s.LastName, r.RoleName
                                FROM staff s LEFT JOIN role r ON s.RoleID = r.RoleID
                                WHERE s.StaffID = @id AND s.PasswordHash = @pw AND s.IsActive = 1";
                    var cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", txtStaffID.Text.Trim());
                    cmd.Parameters.AddWithValue("@pw", txtPassword.Text);
                    var reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        LoggedInStaffID = reader["StaffID"].ToString() ?? "";
                        LoggedInName = $"{reader["FirstName"]} {reader["LastName"]}";
                        LoggedInRole = reader["RoleName"]?.ToString() ?? "Staff";
                        DialogResult = DialogResult.OK;
                        Close();
                    }
                    else
                    {
                        lblError.Text = "❌ รหัสพนักงานหรือรหัสผ่านไม่ถูกต้อง";
                        txtPassword.Clear();
                        txtPassword.Focus();
                    }
                }
                catch (Exception ex)
                {
                    lblError.Text = "⚠ เชื่อมต่อ DB ไม่ได้";
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
        }
    }
}
