namespace HotelApp
{
    partial class MainDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainDashboard));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            lblMenuHeader = new Label();
            btnGuests = new Button();
            btnRooms = new Button();
            btnRoomTypes = new Button();
            btnReservations = new Button();
            btnPayments = new Button();
            btnServices = new Button();
            btnStaff = new Button();
            panel2 = new Panel();
            lblHotelName = new Label();
            lblPageTitle = new Label();
            pnlContent = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();

            // ──────────────────────────────────────
            // panel1 — Sidebar (Enterprise gradient)
            // ──────────────────────────────────────
            panel1.BackColor = AppTheme.BgSidebar;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(lblMenuHeader);
            panel1.Controls.Add(btnGuests);
            panel1.Controls.Add(btnRooms);
            panel1.Controls.Add(btnRoomTypes);
            panel1.Controls.Add(btnReservations);
            panel1.Controls.Add(btnPayments);
            panel1.Controls.Add(btnServices);
            panel1.Controls.Add(btnStaff);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(AppTheme.SidebarWidth, 680);
            panel1.TabIndex = 0;
            panel1.Paint += (s, e) => AppTheme.PaintSidebarGradient(panel1, e);

            // ──────────────────────────────────────
            // pictureBox1 — Logo
            // ──────────────────────────────────────
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(24, 20);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(192, 60);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.BackColor = Color.Transparent;

            // ──────────────────────────────────────
            // lblMenuHeader — "NAVIGATION" label
            // ──────────────────────────────────────
            lblMenuHeader.AutoSize = false;
            lblMenuHeader.ForeColor = AppTheme.TextMuted;
            lblMenuHeader.Font = AppTheme.FontMenuHeader;
            lblMenuHeader.Location = new Point(16, 100);
            lblMenuHeader.Size = new Size(208, 20);
            lblMenuHeader.Name = "lblMenuHeader";
            lblMenuHeader.Text = "    NAVIGATION";
            lblMenuHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblMenuHeader.BackColor = Color.Transparent;

            // ──────────────────────────────────────
            // Sidebar buttons
            // ──────────────────────────────────────
            SetupSidebarButton(btnGuests, "   Guests", 130, 2);
            btnGuests.Name = "btnGuests";
            btnGuests.Click += btnGuests_Click;

            SetupSidebarButton(btnRooms, "   Rooms", 176, 3);
            btnRooms.Name = "btnRooms";
            btnRooms.Click += btnRooms_Click;

            SetupSidebarButton(btnRoomTypes, "   Room Types", 222, 4);
            btnRoomTypes.Name = "btnRoomTypes";
            btnRoomTypes.Click += btnRoomTypes_Click;

            SetupSidebarButton(btnReservations, "   Reservations", 268, 5);
            btnReservations.Name = "btnReservations";
            btnReservations.Click += btnReservations_Click;

            SetupSidebarButton(btnPayments, "   Payments", 314, 6);
            btnPayments.Name = "btnPayments";
            btnPayments.Click += btnPayments_Click;

            SetupSidebarButton(btnServices, "   Services", 360, 7);
            btnServices.Name = "btnServices";
            btnServices.Click += btnServices_Click;

            SetupSidebarButton(btnStaff, "   Staff", 406, 8);
            btnStaff.Name = "btnStaff";
            btnStaff.Click += btnStaff_Click;

            // ──────────────────────────────────────
            // panel2 — Top Header bar (white with border)
            // ──────────────────────────────────────
            panel2.BackColor = AppTheme.BgTopBar;
            panel2.Controls.Add(lblHotelName);
            panel2.Controls.Add(lblPageTitle);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(AppTheme.SidebarWidth, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(900, AppTheme.TopBarHeight);
            panel2.TabIndex = 1;
            panel2.Paint += (s, e) => AppTheme.PaintTopBar(panel2, e);

            // lblHotelName
            lblHotelName.AutoSize = true;
            lblHotelName.Font = AppTheme.FontTopBar;
            lblHotelName.ForeColor = AppTheme.TextPrimary;
            lblHotelName.Location = new Point(20, 20);
            lblHotelName.Name = "lblHotelName";
            lblHotelName.Text = "Logic Grand Hotel";

            // lblPageTitle
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = AppTheme.FontTopBarSub;
            lblPageTitle.ForeColor = AppTheme.TextSecondary;
            lblPageTitle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPageTitle.Location = new Point(600, 24);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Text = "Welcome";

            // ──────────────────────────────────────
            // pnlContent — Main content area
            // ──────────────────────────────────────
            pnlContent.BackColor = AppTheme.BgMain;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(AppTheme.SidebarWidth, AppTheme.TopBarHeight);
            pnlContent.Name = "pnlContent";
            pnlContent.TabIndex = 2;

            // ──────────────────────────────────────
            // MainDashboard (Form)
            // ──────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 680);
            Controls.Add(pnlContent);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MinimumSize = new Size(1000, 600);
            Name = "MainDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Logic Grand Hotel — Enterprise Management System";

            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        /// <summary>
        /// Helper: ตั้งค่า style ให้ปุ่ม sidebar ทุกปุ่มเหมือนกัน
        /// </summary>
        private static void SetupSidebarButton(Button btn, string text, int y, int tabIndex)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = AppTheme.SidebarHover;
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 59, 130, 246);
            btn.BackColor = Color.Transparent;
            btn.ForeColor = AppTheme.TextSidebar;
            btn.Font = AppTheme.FontSidebar;
            btn.Location = new Point(12, y);
            btn.Size = new Size(216, 42);
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(12, 0, 0, 0);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.TabIndex = tabIndex;
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label lblMenuHeader;
        private Button btnGuests;
        private Button btnRooms;
        private Button btnRoomTypes;
        private Button btnReservations;
        private Button btnPayments;
        private Button btnServices;
        private Button btnStaff;
        private Panel panel2;
        private Label lblHotelName;
        private Label lblPageTitle;
        private Panel pnlContent;
    }
}