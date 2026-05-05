namespace HotelApp
{
    partial class FormAddGuest
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAddGuest));
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            chkPDPA = new CheckBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnCancel = new Button();
            btnSave = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(306, 331);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(224, 23);
            txtEmail.TabIndex = 8;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(306, 275);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(224, 23);
            txtPhone.TabIndex = 7;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(306, 216);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(224, 23);
            txtLastName.TabIndex = 6;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(306, 153);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(224, 23);
            txtFirstName.TabIndex = 5;
            // 
            // chkPDPA
            // 
            chkPDPA.AutoSize = true;
            chkPDPA.Location = new Point(307, 370);
            chkPDPA.Name = "chkPDPA";
            chkPDPA.Size = new Size(164, 19);
            chkPDPA.TabIndex = 9;
            chkPDPA.Text = "ยินยอมให้จัดเก็บข้อมูล (PDPA)";
            chkPDPA.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(306, 135);
            label1.Name = "label1";
            label1.Size = new Size(59, 15);
            label1.TabIndex = 10;
            label1.Text = "Firstname";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(306, 196);
            label2.Name = "label2";
            label2.Size = new Size(58, 15);
            label2.TabIndex = 11;
            label2.Text = "Lastname";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(307, 257);
            label3.Name = "label3";
            label3.Size = new Size(41, 15);
            label3.TabIndex = 12;
            label3.Text = "Phone";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(307, 313);
            label4.Name = "label4";
            label4.Size = new Size(36, 15);
            label4.TabIndex = 13;
            label4.Text = "Email";
            // 
            // btnCancel
            // 
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderColor = AppTheme.TextSecondary;
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.BackColor = Color.Transparent;
            btnCancel.ForeColor = AppTheme.TextSecondary;
            btnCancel.Font = AppTheme.FontButton;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.Location = new Point(307, 395);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(101, 34);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Cancel";
            // 
            // btnSave
            // 
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = AppTheme.PrimaryHover;
            btnSave.BackColor = AppTheme.Primary;
            btnSave.ForeColor = AppTheme.TextOnPrimary;
            btnSave.Font = AppTheme.FontButton;
            btnSave.Cursor = Cursors.Hand;
            btnSave.Location = new Point(429, 395);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(101, 34);
            btnSave.TabIndex = 15;
            btnSave.Text = "  Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(340, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(175, 101);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // FormAddGuest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = AppTheme.BgDialog;
            ClientSize = new Size(800, 450);
            Controls.Add(pictureBox1);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(chkPDPA);
            Controls.Add(txtEmail);
            Controls.Add(txtPhone);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "FormAddGuest";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FormAddGuest";
            Load += FormAddGuest_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private CheckBox chkPDPA;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnCancel;
        private Button btnSave;
        private PictureBox pictureBox1;
    }
}