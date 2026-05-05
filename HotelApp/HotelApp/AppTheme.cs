using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HotelApp
{
    /// <summary>
    /// Enterprise Design System — centralized theme for the entire application.
    /// Modern Slate / Blue palette inspired by Tailwind CSS design tokens.
    /// </summary>
    public static class AppTheme
    {
        // ══════════════════════════════════════════════════════════════
        //  COLOR TOKENS
        // ══════════════════════════════════════════════════════════════

        // ── Backgrounds ──
        public static readonly Color BgMain        = Color.FromArgb(248, 250, 252);   // slate-50
        public static readonly Color BgSurface     = Color.FromArgb(255, 255, 255);   // white
        public static readonly Color BgSidebar     = Color.FromArgb(15, 23, 42);      // slate-900
        public static readonly Color BgSidebarAlt  = Color.FromArgb(30, 41, 59);      // slate-800
        public static readonly Color BgTopBar      = Color.FromArgb(255, 255, 255);   // white
        public static readonly Color BgHeader      = Color.FromArgb(241, 245, 249);   // slate-100
        public static readonly Color BgActionBar   = Color.FromArgb(248, 250, 252);   // slate-50
        public static readonly Color BgCard        = Color.FromArgb(255, 255, 255);
        public static readonly Color BgInput       = Color.FromArgb(248, 250, 252);   // slate-50
        public static readonly Color BgDialog      = Color.FromArgb(255, 255, 255);

        // ── Primary ──
        public static readonly Color Primary       = Color.FromArgb(59, 130, 246);    // blue-500
        public static readonly Color PrimaryDark   = Color.FromArgb(29, 78, 216);     // blue-700
        public static readonly Color PrimaryLight  = Color.FromArgb(219, 234, 254);   // blue-100
        public static readonly Color PrimaryHover  = Color.FromArgb(37, 99, 235);     // blue-600

        // ── Semantic ──
        public static readonly Color Success       = Color.FromArgb(16, 185, 129);    // emerald-500
        public static readonly Color SuccessDark   = Color.FromArgb(5, 150, 105);     // emerald-600
        public static readonly Color SuccessLight  = Color.FromArgb(209, 250, 229);   // emerald-100
        public static readonly Color Danger        = Color.FromArgb(239, 68, 68);     // red-500
        public static readonly Color DangerDark    = Color.FromArgb(220, 38, 38);     // red-600
        public static readonly Color DangerLight   = Color.FromArgb(254, 226, 226);   // red-100
        public static readonly Color Warning       = Color.FromArgb(245, 158, 11);    // amber-500
        public static readonly Color WarningDark   = Color.FromArgb(217, 119, 6);     // amber-600
        public static readonly Color WarningLight  = Color.FromArgb(254, 243, 199);   // amber-100
        public static readonly Color Info          = Color.FromArgb(6, 182, 212);     // cyan-500
        public static readonly Color InfoLight     = Color.FromArgb(207, 250, 254);   // cyan-100
        public static readonly Color Purple        = Color.FromArgb(139, 92, 246);    // violet-500
        public static readonly Color PurpleLight   = Color.FromArgb(237, 233, 254);   // violet-100

        // ── Text ──
        public static readonly Color TextPrimary   = Color.FromArgb(15, 23, 42);      // slate-900
        public static readonly Color TextSecondary  = Color.FromArgb(100, 116, 139);   // slate-500
        public static readonly Color TextMuted     = Color.FromArgb(148, 163, 184);   // slate-400
        public static readonly Color TextOnPrimary  = Color.FromArgb(255, 255, 255);
        public static readonly Color TextOnDark    = Color.FromArgb(226, 232, 240);   // slate-200
        public static readonly Color TextSidebar   = Color.FromArgb(148, 163, 184);   // slate-400

        // ── Borders ──
        public static readonly Color Border        = Color.FromArgb(226, 232, 240);   // slate-200
        public static readonly Color BorderLight   = Color.FromArgb(241, 245, 249);   // slate-100
        public static readonly Color BorderFocus   = Color.FromArgb(59, 130, 246);    // blue-500

        // ── Sidebar states ──
        public static readonly Color SidebarHover  = Color.FromArgb(30, 41, 59);      // slate-800
        public static readonly Color SidebarActive = Color.FromArgb(59, 130, 246);    // blue-500

        // ── Grid ──
        public static readonly Color GridAlt       = Color.FromArgb(248, 250, 252);   // slate-50
        public static readonly Color GridSelected  = Color.FromArgb(219, 234, 254);   // blue-100
        public static readonly Color GridHeader    = Color.FromArgb(15, 23, 42);      // slate-900
        public static readonly Color GridLine      = Color.FromArgb(241, 245, 249);   // slate-100

        // ══════════════════════════════════════════════════════════════
        //  FONT TOKENS
        // ══════════════════════════════════════════════════════════════
        public static readonly Font FontTitle      = new("Segoe UI", 18f, FontStyle.Bold);
        public static readonly Font FontSubtitle   = new("Segoe UI", 13f, FontStyle.Bold);
        public static readonly Font FontHeading     = new("Segoe UI", 11f, FontStyle.Bold);
        public static readonly Font FontBody       = new("Segoe UI", 9.75f, FontStyle.Regular);
        public static readonly Font FontBodyBold   = new("Segoe UI", 9.75f, FontStyle.Bold);
        public static readonly Font FontCaption    = new("Segoe UI", 8.25f, FontStyle.Regular);
        public static readonly Font FontCaptionBold = new("Segoe UI", 8.25f, FontStyle.Bold);
        public static readonly Font FontButton     = new("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font FontSidebar    = new("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font FontSidebarBold = new("Segoe UI", 9.5f, FontStyle.Bold);
        public static readonly Font FontBigNumber  = new("Segoe UI", 28f, FontStyle.Bold);
        public static readonly Font FontSmall      = new("Segoe UI", 8f, FontStyle.Regular);
        public static readonly Font FontInput      = new("Segoe UI", 10f, FontStyle.Regular);
        public static readonly Font FontMenuHeader = new("Segoe UI", 7.5f, FontStyle.Bold);
        public static readonly Font FontTopBar     = new("Segoe UI", 14f, FontStyle.Bold);
        public static readonly Font FontTopBarSub  = new("Segoe UI", 9f);

        // ══════════════════════════════════════════════════════════════
        //  DIMENSION TOKENS
        // ══════════════════════════════════════════════════════════════
        public const int SidebarWidth   = 240;
        public const int TopBarHeight   = 64;
        public const int HeaderHeight   = 52;
        public const int ActionBarHeight = 60;
        public const int CardRadius     = 12;
        public const int ButtonRadius   = 8;
        public const int InputRadius    = 6;

        // ══════════════════════════════════════════════════════════════
        //  FACTORY METHODS
        // ══════════════════════════════════════════════════════════════

        /// <summary>
        /// Creates a styled enterprise DataGridView.
        /// </summary>
        public static DataGridView CreateStyledGrid()
        {
            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 44,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = BgSurface,
                BorderStyle = BorderStyle.None,
                GridColor = GridLine,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                RowTemplate = { Height = 42 },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = BgSurface,
                    ForeColor = TextPrimary,
                    SelectionBackColor = GridSelected,
                    SelectionForeColor = PrimaryDark,
                    Font = FontBody,
                    Padding = new Padding(8, 6, 8, 6)
                },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = GridAlt,
                    ForeColor = TextPrimary,
                    SelectionBackColor = GridSelected,
                    SelectionForeColor = PrimaryDark,
                },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = GridHeader,
                    ForeColor = TextOnPrimary,
                    Font = FontBodyBold,
                    SelectionBackColor = GridHeader,
                    SelectionForeColor = TextOnPrimary,
                    Padding = new Padding(8, 6, 8, 6),
                    Alignment = DataGridViewContentAlignment.MiddleLeft
                }
            };
            return dgv;
        }

        /// <summary>
        /// Creates a modern flat button with hover effects.
        /// </summary>
        public static Button CreateButton(string text, Color bg, Color fg, int width = 130, int height = 38)
        {
            var btn = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = fg,
                Size = new Size(width, height),
                Font = FontButton,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 10, 0),
                TextAlign = ContentAlignment.MiddleCenter,
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = DarkenColor(bg, 15);
            btn.FlatAppearance.MouseDownBackColor = DarkenColor(bg, 30);
            return btn;
        }

        /// <summary>
        /// Creates a modern outlined/ghost button.
        /// </summary>
        public static Button CreateOutlineButton(string text, Color accent, int width = 130, int height = 38)
        {
            var btn = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = accent,
                Size = new Size(width, height),
                Font = FontButton,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 10, 0),
            };
            btn.FlatAppearance.BorderColor = accent;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, accent.R, accent.G, accent.B);
            return btn;
        }

        /// <summary>
        /// Creates a styled TextBox for forms.
        /// </summary>
        public static TextBox CreateInput(int width = 260)
        {
            return new TextBox
            {
                Size = new Size(width, 32),
                Font = FontInput,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = BgInput,
            };
        }

        /// <summary>
        /// Creates a styled ComboBox for forms.
        /// </summary>
        public static ComboBox CreateComboBox(int width = 260)
        {
            return new ComboBox
            {
                Size = new Size(width, 32),
                Font = FontInput,
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat,
                BackColor = BgInput,
            };
        }

        /// <summary>
        /// Creates a styled Label for form fields.
        /// </summary>
        public static Label CreateFieldLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = FontBodyBold,
                ForeColor = TextPrimary,
                AutoSize = true,
            };
        }

        // ══════════════════════════════════════════════════════════════
        //  PAINTING HELPERS
        // ══════════════════════════════════════════════════════════════

        /// <summary>
        /// Draws a rounded rectangle path.
        /// </summary>
        public static GraphicsPath GetRoundedRect(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Paints a panel with rounded corners and optional shadow illusion.
        /// </summary>
        public static void PaintRoundedPanel(Panel p, PaintEventArgs e, int radius, Color fill)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(1, 1, p.Width - 3, p.Height - 3);

            // shadow
            using var shadowBrush = new SolidBrush(Color.FromArgb(12, 0, 0, 0));
            using var shadowPath = GetRoundedRect(new Rectangle(rect.X + 2, rect.Y + 2, rect.Width, rect.Height), radius);
            e.Graphics.FillPath(shadowBrush, shadowPath);

            // fill
            using var path = GetRoundedRect(rect, radius);
            using var brush = new SolidBrush(fill);
            e.Graphics.FillPath(brush, path);

            // subtle border
            using var pen = new Pen(Color.FromArgb(20, 0, 0, 0), 1f);
            e.Graphics.DrawPath(pen, path);
        }

        /// <summary>
        /// Paints a gradient sidebar background.
        /// </summary>
        public static void PaintSidebarGradient(Panel p, PaintEventArgs e)
        {
            using var brush = new LinearGradientBrush(
                p.ClientRectangle,
                BgSidebar,
                Color.FromArgb(20, 30, 50),
                LinearGradientMode.Vertical);
            e.Graphics.FillRectangle(brush, p.ClientRectangle);
        }

        /// <summary>
        /// Paints a top bar with a subtle bottom border.
        /// </summary>
        public static void PaintTopBar(Panel p, PaintEventArgs e)
        {
            e.Graphics.Clear(BgTopBar);
            using var pen = new Pen(Border, 1f);
            e.Graphics.DrawLine(pen, 0, p.Height - 1, p.Width, p.Height - 1);
        }

        /// <summary>
        /// Darkens a color by a percentage amount.
        /// </summary>
        public static Color DarkenColor(Color color, int percent)
        {
            float factor = 1f - (percent / 100f);
            return Color.FromArgb(color.A,
                (int)(color.R * factor),
                (int)(color.G * factor),
                (int)(color.B * factor));
        }

        /// <summary>
        /// Lightens a color by a percentage amount.
        /// </summary>
        public static Color LightenColor(Color color, int percent)
        {
            float factor = percent / 100f;
            return Color.FromArgb(color.A,
                (int)(color.R + (255 - color.R) * factor),
                (int)(color.G + (255 - color.G) * factor),
                (int)(color.B + (255 - color.B) * factor));
        }

        /// <summary>
        /// Applies enterprise dialog styling to a Form.
        /// </summary>
        public static void StyleDialog(Form form, string title, int width = 480, int height = 400)
        {
            form.Text = title;
            form.Size = new Size(width, height);
            form.StartPosition = FormStartPosition.CenterParent;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.BackColor = BgDialog;
            form.Font = FontBody;
        }

        /// <summary>
        /// Creates a dialog header panel with title.
        /// </summary>
        public static Panel CreateDialogHeader(string title)
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = BgSidebar,
                Padding = new Padding(24, 0, 24, 0),
            };
            var lbl = new Label
            {
                Text = title,
                Font = FontSubtitle,
                ForeColor = TextOnPrimary,
                AutoSize = true,
                Location = new Point(24, 17),
            };
            header.Controls.Add(lbl);
            return header;
        }

        /// <summary>
        /// Creates a separator line.
        /// </summary>
        public static Panel CreateSeparator()
        {
            return new Panel
            {
                Dock = DockStyle.Top,
                Height = 1,
                BackColor = Border,
                Margin = new Padding(0),
            };
        }
    }
}
