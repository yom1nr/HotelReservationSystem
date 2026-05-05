using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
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
            lblHotelName.Text = "Logic Grand Hotel";
            lblPageTitle.Text = $"{_staffName}  |  {_staffRole}";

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
                    _activeButton.ForeColor = AppTheme.TextSidebar;
                    _activeButton.Font = AppTheme.FontSidebar;
                    _activeButton = null;
                }
                lblPageTitle.Text = $"{_staffName}  |  {_staffRole}";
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
                b.ForeColor = AppTheme.TextSidebar;
                b.Font = AppTheme.FontSidebar;
            }
            btn.BackColor = Color.FromArgb(30, 59, 130, 246);
            btn.ForeColor = AppTheme.SidebarActive;
            btn.Font = AppTheme.FontSidebarBold;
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
                BackColor = AppTheme.BgMain,
                Padding = new Padding(32, 28, 32, 28)
            };

            // ── Welcome banner ──
            var bannerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 90,
                BackColor = Color.Transparent,
                Padding = new Padding(0)
            };
            bannerPanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, bannerPanel.Width - 1, bannerPanel.Height - 1);
                using var path = AppTheme.GetRoundedRect(rect, AppTheme.CardRadius);
                using var gradientBrush = new LinearGradientBrush(
                    rect, AppTheme.BgSidebar, Color.FromArgb(30, 64, 110), LinearGradientMode.Horizontal);
                e.Graphics.FillPath(gradientBrush, path);
            };

            var lblWelcome = new Label
            {
                Text = $"Welcome back, {_staffName}",
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(32, 18),
                BackColor = Color.Transparent,
            };
            var lblDate = new Label
            {
                Text = DateTime.Now.ToString("dddd, dd MMMM yyyy"),
                Font = AppTheme.FontBody,
                ForeColor = AppTheme.TextMuted,
                AutoSize = true,
                Location = new Point(32, 54),
                BackColor = Color.Transparent,
            };
            bannerPanel.Controls.AddRange(new Control[] { lblWelcome, lblDate });
            outer.Controls.Add(bannerPanel);

            // spacer
            outer.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 24, BackColor = Color.Transparent });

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
                Height = 340,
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

            // Card definitions: (title, value, subtitle, iconLetter, accentColor)
            var cards = new (string title, string value, string sub, string icon, Color accent)[]
            {
                ("Available Rooms",  $"{availableRooms}",       $"of {totalRooms} rooms",  "A", AppTheme.Success),
                ("Occupied",         $"{occupiedRooms}",        "rooms in use",             "O", AppTheme.Danger),
                ("Maintenance",      $"{maintenanceRooms}",     "under repair",             "M", AppTheme.Warning),
                ("Today Check-in",   $"{todayReservations}",    "reservations",             "C", AppTheme.Primary),
                ("Pending",          $"{pendingReservations}",  "awaiting confirm",         "P", AppTheme.Purple),
                ("Total Guests",     $"{totalGuests}",          "registered",               "G", AppTheme.Info),
                ("Active Staff",     $"{totalStaff}",           "employees",                "S", Color.FromArgb(71, 85, 105)),
                ("Revenue",          $"{monthlyRevenue:N0} B",  "this month",               "R", AppTheme.SuccessDark),
            };

            for (int i = 0; i < cards.Length; i++)
            {
                var c = cards[i];
                grid.Controls.Add(CreateStatCard(c.title, c.value, c.sub, c.icon, c.accent), i % 4, i / 4);
            }

            outer.Controls.Add(grid);
            // Reverse order so banner is on top
            outer.Controls.SetChildIndex(bannerPanel, 0);

            pnlContent.Controls.Add(outer);
        }

        private Panel CreateStatCard(string title, string value, string subtitle, string iconLetter, Color accent)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(8),
                BackColor = Color.Transparent,
            };
            card.Paint += (s, e) => AppTheme.PaintRoundedPanel(card, e, AppTheme.CardRadius, AppTheme.BgCard);

            // ── Accent bar (left edge) ──
            var accentBar = new Panel
            {
                Location = new Point(2, 12),
                Size = new Size(4, 40),
                BackColor = accent,
            };

            // ── Icon circle ──
            var iconPanel = new Panel
            {
                Size = new Size(46, 46),
                Location = new Point(20, 18),
                BackColor = Color.Transparent
            };
            iconPanel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var bgBrush = new SolidBrush(Color.FromArgb(25, accent.R, accent.G, accent.B));
                e.Graphics.FillEllipse(bgBrush, 0, 0, 44, 44);

                using var font = new Font("Segoe UI", 16f, FontStyle.Bold);
                using var textBrush = new SolidBrush(accent);
                var sz = e.Graphics.MeasureString(iconLetter, font);
                e.Graphics.DrawString(iconLetter, font, textBrush,
                    (44 - sz.Width) / 2, (44 - sz.Height) / 2);
            };

            // ── Value label ──
            var lblValue = new Label
            {
                Text = value,
                Font = AppTheme.FontBigNumber,
                ForeColor = AppTheme.TextPrimary,
                AutoSize = true,
                Location = new Point(78, 10),
                BackColor = Color.Transparent,
            };

            // ── Title label ──
            var lblTitle = new Label
            {
                Text = title,
                Font = AppTheme.FontBodyBold,
                ForeColor = AppTheme.TextPrimary,
                AutoSize = true,
                Location = new Point(20, 78),
                BackColor = Color.Transparent,
            };

            // ── Subtitle ──
            var lblSub = new Label
            {
                Text = subtitle,
                Font = AppTheme.FontCaption,
                ForeColor = AppTheme.TextSecondary,
                AutoSize = true,
                Location = new Point(20, 100),
                BackColor = Color.Transparent,
            };

            card.Controls.AddRange(new Control[] { accentBar, iconPanel, lblValue, lblTitle, lblSub });
            return card;
        }

        // ── Sidebar click handlers ────────────────────────────────────────────
        private void btnGuests_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnGuests);
            lblPageTitle.Text = "Guest Management";
            LoadFormIntoPanel(new FormGuest());
        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnRooms);
            lblPageTitle.Text = "Room Management";
            LoadFormIntoPanel(new FormRoom());
        }

        private void btnRoomTypes_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnRoomTypes);
            lblPageTitle.Text = "Room Type Configuration";
            LoadFormIntoPanel(new FormRoomType());
        }

        private void btnReservations_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnReservations);
            lblPageTitle.Text = "Reservation Management";
            LoadFormIntoPanel(new FormReservation());
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnPayments);
            lblPageTitle.Text = "Payment Processing";
            LoadFormIntoPanel(new FormPayment());
        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnServices);
            lblPageTitle.Text = "Service Catalog";
            LoadFormIntoPanel(new FormService());
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnStaff);
            lblPageTitle.Text = "Staff Administration";
            LoadFormIntoPanel(new FormStaff());
        }
    }
}
