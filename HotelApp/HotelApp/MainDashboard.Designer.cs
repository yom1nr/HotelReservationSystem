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
            // panel1 — Sidebar
            // ──────────────────────────────────────
            panel1.BackColor = Color.FromArgb(28, 37, 65);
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
            panel1.Size = new Size(200, 620);
            panel1.TabIndex = 0;

            // ──────────────────────────────────────
            // pictureBox1 — Logo
            // ──────────────────────────────────────
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(18, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(164, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;

            // ──────────────────────────────────────
            // lblMenuHeader — "MENU" label
            // ──────────────────────────────────────
            lblMenuHeader.AutoSize = false;
            lblMenuHeader.ForeColor = Color.FromArgb(120, 150, 200);
            lblMenuHeader.Font = new Font("Segoe UI", 7.5f, FontStyle.Bold);
            lblMenuHeader.Location = new Point(12, 98);
            lblMenuHeader.Size = new Size(176, 20);
            lblMenuHeader.Name = "lblMenuHeader";
            lblMenuHeader.Text = "  MAIN MENU";
            lblMenuHeader.TextAlign = ContentAlignment.MiddleLeft;

            // ──────────────────────────────────────
            // Sidebar buttons
            // ──────────────────────────────────────
            SetupSidebarButton(btnGuests, "👥   Guests", 122, 2);
            btnGuests.Name = "btnGuests";
            btnGuests.Click += btnGuests_Click;

            SetupSidebarButton(btnRooms, "🛏️   Rooms", 168, 3);
            btnRooms.Name = "btnRooms";
            btnRooms.Click += btnRooms_Click;

            SetupSidebarButton(btnRoomTypes, "🏷️   Room Types", 214, 4);
            btnRoomTypes.Name = "btnRoomTypes";
            btnRoomTypes.Click += btnRoomTypes_Click;

            SetupSidebarButton(btnReservations, "📅   Reservations", 260, 5);
            btnReservations.Name = "btnReservations";
            btnReservations.Click += btnReservations_Click;

            SetupSidebarButton(btnPayments, "💳   Payments", 306, 6);
            btnPayments.Name = "btnPayments";
            btnPayments.Click += btnPayments_Click;

            SetupSidebarButton(btnServices, "🛎️   Services", 352, 7);
            btnServices.Name = "btnServices";
            btnServices.Click += btnServices_Click;

            SetupSidebarButton(btnStaff, "👔   Staff", 398, 8);
            btnStaff.Name = "btnStaff";
            btnStaff.Click += btnStaff_Click;

            // ──────────────────────────────────────
            // panel2 — Top Header bar
            // ──────────────────────────────────────
            panel2.BackColor = Color.FromArgb(20, 28, 55);
            panel2.Controls.Add(lblHotelName);
            panel2.Controls.Add(lblPageTitle);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(200, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 60);
            panel2.TabIndex = 1;

            // lblHotelName
            lblHotelName.AutoSize = true;
            lblHotelName.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
            lblHotelName.ForeColor = Color.White;
            lblHotelName.Location = new Point(16, 14);
            lblHotelName.Name = "lblHotelName";
            lblHotelName.Text = "🏨  Logic Grand Hotel";

            // lblPageTitle
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 9.5f);
            lblPageTitle.ForeColor = Color.FromArgb(160, 185, 230);
            lblPageTitle.Location = new Point(280, 22);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Text = "Welcome";

            // ──────────────────────────────────────
            // pnlContent — Main content area
            // ──────────────────────────────────────
            pnlContent.BackColor = Color.FromArgb(238, 242, 250);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(200, 60);
            pnlContent.Name = "pnlContent";
            pnlContent.TabIndex = 2;

            // ──────────────────────────────────────
            // MainDashboard (Form)
            // ──────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1060, 620);
            Controls.Add(pnlContent);
            Controls.Add(panel2);
            Controls.Add(panel1);
            MinimumSize = new Size(900, 550);
            Name = "MainDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Logic Grand Hotel — Hotel Management System";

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
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 73, 120);
            btn.BackColor = Color.Transparent;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            btn.Location = new Point(8, y);
            btn.Size = new Size(184, 40);
            btn.Text = text;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(8, 0, 0, 0);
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