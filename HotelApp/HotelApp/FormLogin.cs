using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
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
            Text = "Logic Grand Hotel — Sign In";
            Size = new Size(900, 560);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = AppTheme.BgSidebar;

            // ── Gradient background ──
            Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(
                    ClientRectangle,
                    Color.FromArgb(15, 23, 42),
                    Color.FromArgb(30, 58, 95),
                    LinearGradientMode.ForwardDiagonal);
                e.Graphics.FillRectangle(brush, ClientRectangle);
            };

            // ── Left branding panel ──
            var pnlBrand = new Panel
            {
                Location = new Point(60, 140),
                Size = new Size(340, 280),
                BackColor = Color.Transparent,
            };

            // ── Light rounded background for logo ──
            var pnlLogoBg = new Panel
            {
                Size = new Size(140, 140),
                Location = new Point(0, 0),
                BackColor = Color.Transparent,
            };
            pnlLogoBg.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = AppTheme.GetRoundedRect(new Rectangle(0, 0, 138, 138), 20);
                using var brush = new SolidBrush(Color.FromArgb(220, 255, 255, 255));
                e.Graphics.FillPath(brush, path);
            };

            // ── Logo image ──
            var picLogo = new PictureBox
            {
                Size = new Size(100, 100),
                Location = new Point(20, 20),
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom,
            };
            var logoPath = Path.Combine(Application.StartupPath, "logo.png");
            if (File.Exists(logoPath))
                picLogo.Image = Image.FromFile(logoPath);

            var lblBrand = new Label
            {
                Text = "Logic Grand\nHotel",
                Font = new Font("Segoe UI", 32f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(0, 160),
            };

            pnlLogoBg.Controls.Add(picLogo);
            pnlBrand.Controls.AddRange(new Control[] { pnlLogoBg, lblBrand });

            // ── Right login card ──
            var pnlCard = new Panel
            {
                Location = new Point(480, 60),
                Size = new Size(360, 430),
                BackColor = Color.Transparent,
            };
            pnlCard.Paint += (s, e) =>
            {
                AppTheme.PaintRoundedPanel(pnlCard, e, AppTheme.CardRadius, AppTheme.BgSurface);
            };

            var lblSignIn = new Label
            {
                Text = "Sign In",
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = AppTheme.TextPrimary,
                AutoSize = true,
                Location = new Point(36, 36),
            };
            var lblSignInSub = new Label
            {
                Text = "Enter your credentials to continue",
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextSecondary,
                AutoSize = true,
                Location = new Point(36, 72),
            };

            var lblID = new Label
            {
                Text = "Staff ID",
                Font = AppTheme.FontBodyBold,
                ForeColor = AppTheme.TextPrimary,
                AutoSize = true,
                Location = new Point(36, 120),
            };
            txtStaffID = new TextBox
            {
                Location = new Point(36, 144),
                Size = new Size(288, 34),
                Font = new Font("Segoe UI", 11f),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.BgInput,
            };

            var lblPW = new Label
            {
                Text = "Password",
                Font = AppTheme.FontBodyBold,
                ForeColor = AppTheme.TextPrimary,
                AutoSize = true,
                Location = new Point(36, 195),
            };
            txtPassword = new TextBox
            {
                Location = new Point(36, 219),
                Size = new Size(288, 34),
                PasswordChar = '\u25CF',
                Font = new Font("Segoe UI", 11f),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppTheme.BgInput,
            };

            var lblError = new Label
            {
                Text = "",
                Location = new Point(36, 268),
                Size = new Size(288, 22),
                ForeColor = AppTheme.Danger,
                Font = AppTheme.FontCaption,
            };

            var btnLogin = new Button
            {
                Text = "Sign In",
                Location = new Point(36, 300),
                Size = new Size(288, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = AppTheme.Primary,
                ForeColor = AppTheme.TextOnPrimary,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = AppTheme.PrimaryHover;
            btnLogin.FlatAppearance.MouseDownBackColor = AppTheme.PrimaryDark;

            var lblFooter = new Label
            {
                Text = "v2.0  Enterprise Edition",
                Font = AppTheme.FontSmall,
                ForeColor = AppTheme.TextMuted,
                AutoSize = true,
                Location = new Point(120, 370),
            };

            pnlCard.Controls.AddRange(new Control[]
            {
                lblSignIn, lblSignInSub, lblID, txtStaffID,
                lblPW, txtPassword, lblError, btnLogin, lblFooter
            });

            Controls.AddRange(new Control[] { pnlBrand, pnlCard });

            // ── Enter key → login ──
            AcceptButton = btnLogin;

            btnLogin.Click += (s, e) =>
            {
                lblError.Text = "";

                if (string.IsNullOrWhiteSpace(txtStaffID.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    lblError.Text = "Please enter both Staff ID and Password";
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
                        lblError.Text = "Invalid Staff ID or Password";
                        txtPassword.Clear();
                        txtPassword.Focus();
                    }
                }
                catch (Exception ex)
                {
                    lblError.Text = "Database connection failed";
                    MessageBox.Show("Database Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
        }
    }
}
