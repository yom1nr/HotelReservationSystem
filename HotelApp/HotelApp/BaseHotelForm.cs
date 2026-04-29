using System.Drawing;
using System.Windows.Forms;

namespace HotelApp
{
    /// <summary>
    /// Base class for all sub-forms embedded inside MainDashboard.
    /// </summary>
    public class BaseHotelForm : Form
    {
        public event EventHandler? GoHome;
        protected void FireGoHome() => GoHome?.Invoke(this, EventArgs.Empty);

        /// <summary>
        /// สร้าง Header panel พร้อมช่องค้นหาและปุ่มหน้าหลัก
        /// </summary>
        protected Panel CreateHeaderPanel(string title, TextBox? searchBox = null)
        {
            var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(28, 37, 65) };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(16, 15)
            };

            var btnHome = new Button
            {
                Text = "🏠  หน้าหลัก",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 73, 120),
                ForeColor = Color.White,
                Size = new Size(115, 32),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.Click += (s, e) => FireGoHome();

            header.Controls.Add(lblTitle);

            // ── Search box (ถ้ามี) ──
            if (searchBox != null)
            {
                searchBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                searchBox.Size = new Size(200, 28);
                searchBox.Font = new Font("Segoe UI", 10f);
                searchBox.PlaceholderText = "🔍 ค้นหา...";
                searchBox.BorderStyle = BorderStyle.FixedSingle;
                header.Controls.Add(searchBox);
                header.Layout += (s, e) =>
                {
                    btnHome.Location = new Point(header.Width - btnHome.Width - 12, 12);
                    searchBox.Location = new Point(header.Width - btnHome.Width - searchBox.Width - 24, 14);
                };
            }
            else
            {
                header.Layout += (s, e) => btnHome.Location = new Point(header.Width - btnHome.Width - 12, 12);
            }

            header.Controls.Add(btnHome);
            return header;
        }

        /// <summary>
        /// กรองตาราง DataGridView จากคำค้นหา
        /// </summary>
        protected void FilterGrid(DataGridView dgv, string keyword)
        {
            if (dgv.DataSource is System.Data.DataTable dt)
            {
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    dt.DefaultView.RowFilter = "";
                    return;
                }

                var clauses = new System.Collections.Generic.List<string>();
                foreach (System.Data.DataColumn col in dt.Columns)
                {
                    if (col.DataType == typeof(string))
                        clauses.Add($"[{col.ColumnName}] LIKE '%{keyword.Replace("'", "''")}%'");
                    else
                        clauses.Add($"CONVERT([{col.ColumnName}], 'System.String') LIKE '%{keyword.Replace("'", "''")}%'");
                }
                dt.DefaultView.RowFilter = string.Join(" OR ", clauses);
            }
        }

        protected DataGridView CreateDataGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Color.FromArgb(220, 225, 235),
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(35, 40, 60),
                    SelectionBackColor = Color.FromArgb(195, 215, 245),
                    SelectionForeColor = Color.FromArgb(20, 30, 60),
                    Font = new Font("Segoe UI", 9.5f),
                    Padding = new Padding(4, 4, 4, 4)
                },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(245, 248, 255)
                },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(40, 58, 100),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    SelectionBackColor = Color.FromArgb(40, 58, 100),
                    Padding = new Padding(4, 4, 4, 4)
                }
            };
        }

        protected Button CreateBtn(string text, Color back, int width = 120)
        {
            var btn = new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                BackColor = back,
                ForeColor = Color.White,
                Size = new Size(width, 36),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        protected Panel CreateActionBar(params Button[] buttons)
        {
            var bar = new Panel { Dock = DockStyle.Bottom, Height = 56, BackColor = Color.FromArgb(240, 244, 252) };
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(12, 10, 0, 10)
            };
            foreach (var b in buttons) flow.Controls.Add(b);
            bar.Controls.Add(flow);
            return bar;
        }
    }
}
