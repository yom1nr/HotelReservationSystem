using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace HotelApp
{
    public partial class MainDashboard : Form
    {
        private Button? _activeButton = null;
        private readonly string _staffId;
        private readonly string _staffName;
        private readonly string _staffRole;

        public MainDashboard(string staffId, string staffName, string role)
        {
            _staffId = staffId;
            _staffName = staffName;
            _staffRole = role;

            InitializeComponent();

            // ── แสดงชื่อโรงแรมและข้อมูลผู้ล็อกอิน ──
            lblHotelName.Text = "🏨  Logic Grand Hotel";
            lblPageTitle.Text = $"👤 {_staffName} ({_staffRole})";

            // ── Role-based: ซ่อนเมนู Staff ถ้าไม่ใช่ Admin ──
            if (!_staffRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnStaff.Visible = false;
            }

            ShowDashboard();
        }

        // ── Load any sub-form into content panel ──────────────────────────────
        private void LoadFormIntoPanel(BaseHotelForm form)
        {
            pnlContent.Controls.Clear();
            form.GoHome += (s, e) =>
            {
                if (_activeButton != null)
                {
                    _activeButton.BackColor = Color.Transparent;
                    _activeButton.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
                    _activeButton = null;
                }
                lblPageTitle.Text = $"👤 {_staffName} ({_staffRole})";
                ShowDashboard();
            };
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(form);
            form.Show();
        }

        // ── Highlight active sidebar button ───────────────────────────────────
        private void SetActiveButton(Button btn)
        {
            Button[] all = { btnGuests, btnRooms, btnRoomTypes, btnReservations, btnPayments, btnServices, btnStaff };
            foreach (var b in all)
            {
                b.BackColor = Color.Transparent;
                b.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            }
            btn.BackColor = Color.FromArgb(52, 73, 120);
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            _activeButton = btn;
        }

        // ══════════════════════════════════════════════════════════════════════
        //  3.2 DASHBOARD — สรุปสถิติ (Redesigned)
        // ══════════════════════════════════════════════════════════════════════
        private void ShowDashboard()
        {
            pnlContent.Controls.Clear();

            var outer = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(238, 242, 250),
                Padding = new Padding(32, 24, 32, 24)
            };

            // ── Welcome banner ──
            var bannerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(28, 37, 65),
                Padding = new Padding(24, 0, 24, 0)
            };
            bannerPanel.Paint += (s, e) => RoundedPanelPaint(bannerPanel, e, 12, Color.FromArgb(28, 37, 65));

            var lblWelcome = new Label
            {
                Text = $"Welcome, {_staffName}",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(28, 14),
                AutoSize = true
            };
            var lblDate = new Label
            {
                Text = DateTime.Now.ToString("dddd, dd MMMM yyyy"),
                Font = new Font("Segoe UI", 10f),
                ForeColor = Color.FromArgb(160, 185, 230),
                Location = new Point(28, 48),
                AutoSize = true
            };
            bannerPanel.Controls.AddRange(new Control[] { lblWelcome, lblDate });
            outer.Controls.Add(bannerPanel);

            // spacer
            outer.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 20, BackColor = Color.Transparent });

            // ── Query stats from DB ──
            int totalRooms = 0, availableRooms = 0, occupiedRooms = 0, maintenanceRooms = 0;
            int totalGuests = 0, todayReservations = 0, pendingReservations = 0;
            decimal monthlyRevenue = 0;
            int totalStaff = 0;

            try
            {
                using var conn = new MySqlConnection(DBConfig.ConnectionString);
                conn.Open();
                totalRooms = Convert.ToInt32(new MySqlCommand("SELECT COUNT(*) FROM room", conn).ExecuteScalar());
                availableRooms = Convert.ToInt32(new MySqlCommand("SELECT COUNT(*) FROM room WHERE Status='Available'", conn).ExecuteScalar());
                occupiedRooms = Convert.ToInt32(new MySqlCommand("SELECT COUNT(*) FROM room WHERE Status='Occupied'", conn).ExecuteScalar());
                maintenanceRooms = Convert.ToInt32(new MySqlCommand("SELECT COUNT(*) FROM room WHERE Status='Maintenance'", conn).ExecuteScalar());
                totalGuests = Convert.ToInt32(new MySqlCommand("SELECT COUNT(*) FROM guest", conn).ExecuteScalar());
                todayReservations = Convert.ToInt32(new MySqlCommand("SELECT COUNT(*) FROM reservation WHERE CheckInDate = CURDATE()", conn).ExecuteScalar());
                pendingReservations = Convert.ToInt32(new MySqlCommand("SELECT COUNT(*) FROM reservation WHERE ResStatus='Pending'", conn).ExecuteScalar());
                totalStaff = Convert.ToInt32(new MySqlCommand("SELECT COUNT(*) FROM staff WHERE IsActive=1", conn).ExecuteScalar());
                var rev = new MySqlCommand("SELECT IFNULL(SUM(Amount),0) FROM payment WHERE PaymentStatus='Paid' AND MONTH(PaymentDate)=MONTH(CURDATE()) AND YEAR(PaymentDate)=YEAR(CURDATE())", conn).ExecuteScalar();
                monthlyRevenue = Convert.ToDecimal(rev);
            }
            catch { }

            // ── Cards grid: 4 columns ──
            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 320,
                ColumnCount = 4,
                RowCount = 2,
                BackColor = Color.Transparent,
                Padding = new Padding(0)
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            // Card definitions: (title, value, subtitle, iconLetter, bgColor, accentColor)
            var cards = new (string title, string value, string sub, string icon, Color bg, Color accent)[]
            {
                ("Available Rooms",   $"{availableRooms}",          $"of {totalRooms} rooms",     "A",  Color.FromArgb(240, 253, 244), Color.FromArgb(22, 163, 74)),
                ("Occupied",          $"{occupiedRooms}",           "rooms in use",               "O",  Color.FromArgb(254, 242, 242), Color.FromArgb(220, 38, 38)),
                ("Maintenance",       $"{maintenanceRooms}",        "under repair",               "M",  Color.FromArgb(255, 251, 235), Color.FromArgb(202, 138, 4)),
                ("Today Check-in",    $"{todayReservations}",       "reservations",               "C",  Color.FromArgb(239, 246, 255), Color.FromArgb(37, 99, 235)),
                ("Pending",           $"{pendingReservations}",     "awaiting confirm",           "P",  Color.FromArgb(245, 243, 255), Color.FromArgb(124, 58, 237)),
                ("Total Guests",      $"{totalGuests}",             "registered",                 "G",  Color.FromArgb(240, 249, 255), Color.FromArgb(14, 116, 144)),
                ("Active Staff",      $"{totalStaff}",              "employees",                  "S",  Color.FromArgb(241, 245, 249), Color.FromArgb(71, 85, 105)),
                ("Revenue",           $"{monthlyRevenue:N0} B",     "this month",                 "R",  Color.FromArgb(236, 253, 245), Color.FromArgb(5, 150, 105)),
            };

            for (int i = 0; i < cards.Length; i++)
            {
                var c = cards[i];
                grid.Controls.Add(CreateStatCard(c.title, c.value, c.sub, c.icon, c.bg, c.accent), i % 4, i / 4);
            }

            outer.Controls.Add(grid);
            // Reverse order so banner is on top
            outer.Controls.SetChildIndex(bannerPanel, 0);

            pnlContent.Controls.Add(outer);
        }

        private Panel CreateStatCard(string title, string value, string subtitle, string iconLetter, Color bg, Color accent)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(8),
                BackColor = bg
            };
            card.Paint += (s, e) => RoundedPanelPaint(card, e, 10, bg);

            // ── Accent bar (left edge) ──
            var accentBar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = accent
            };

            // ── Icon circle ──
            var iconPanel = new Panel
            {
                Size = new Size(44, 44),
                Location = new Point(20, 16),
                BackColor = Color.Transparent
            };
            iconPanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    iconPanel.ClientRectangle, accent, Color.FromArgb(180, accent.R, accent.G, accent.B),
                    System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal);
                e.Graphics.FillEllipse(brush, 0, 0, 42, 42);

                using var font = new Font("Segoe UI", 16f, FontStyle.Bold);
                var sz = e.Graphics.MeasureString(iconLetter, font);
                e.Graphics.DrawString(iconLetter, font, Brushes.White,
                    (42 - sz.Width) / 2, (42 - sz.Height) / 2);
            };

            // ── Value label ──
            var lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 26f, FontStyle.Bold),
                ForeColor = accent,
                AutoSize = true,
                Location = new Point(76, 8)
            };

            // ── Title label ──
            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81),
                AutoSize = true,
                Location = new Point(20, 72)
            };

            // ── Subtitle ──
            var lblSub = new Label
            {
                Text = subtitle,
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(130, 140, 155),
                AutoSize = true,
                Location = new Point(20, 95)
            };

            card.Controls.AddRange(new Control[] { accentBar, iconPanel, lblValue, lblTitle, lblSub });
            return card;
        }

        /// <summary>
        /// Helper: วาด background สี่เหลี่ยมมุมมน
        /// </summary>
        private static void RoundedPanelPaint(Panel p, PaintEventArgs e, int radius, Color fill)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var path = new System.Drawing.Drawing2D.GraphicsPath();
            var r = new Rectangle(0, 0, p.Width - 1, p.Height - 1);
            int d = radius * 2;
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            using var brush = new SolidBrush(fill);
            e.Graphics.FillPath(brush, path);
        }

        // ── Sidebar click handlers ────────────────────────────────────────────
        private void btnGuests_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnGuests);
            lblPageTitle.Text = "Guests — จัดการลูกค้า";
            LoadFormIntoPanel(new FormGuest());
        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnRooms);
            lblPageTitle.Text = "Rooms — ห้องพัก";
            LoadFormIntoPanel(new FormRoom());
        }

        private void btnRoomTypes_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnRoomTypes);
            lblPageTitle.Text = "Room Types — ประเภทห้องพัก";
            LoadFormIntoPanel(new FormRoomType());
        }

        private void btnReservations_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnReservations);
            lblPageTitle.Text = "Reservations — การจอง";
            LoadFormIntoPanel(new FormReservation());
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnPayments);
            lblPageTitle.Text = "Payments — การชำระเงิน";
            LoadFormIntoPanel(new FormPayment());
        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnServices);
            lblPageTitle.Text = "Services — บริการเสริม";
            LoadFormIntoPanel(new FormService());
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnStaff);
            lblPageTitle.Text = "Staff — จัดการพนักงาน";
            LoadFormIntoPanel(new FormStaff());
        }
    }
}
