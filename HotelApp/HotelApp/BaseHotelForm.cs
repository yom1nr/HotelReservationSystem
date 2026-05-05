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
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = AppTheme.HeaderHeight,
                BackColor = AppTheme.BgSurface,
            };
            header.Paint += (s, e) =>
            {
                using var pen = new Pen(AppTheme.Border, 1f);
                e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = AppTheme.FontSubtitle,
                ForeColor = AppTheme.TextPrimary,
                AutoSize = true,
                Location = new Point(20, 15)
            };

            var btnHome = AppTheme.CreateOutlineButton("  Dashboard", AppTheme.Primary, 120, 32);
            btnHome.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHome.Click += (s, e) => FireGoHome();

            header.Controls.Add(lblTitle);

            // ── Search box (ถ้ามี) ──
            if (searchBox != null)
            {
                searchBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                searchBox.Size = new Size(240, 30);
                searchBox.Font = AppTheme.FontInput;
                searchBox.PlaceholderText = "  Search...";
                searchBox.BorderStyle = BorderStyle.FixedSingle;
                searchBox.BackColor = AppTheme.BgInput;
                header.Controls.Add(searchBox);
                header.Layout += (s, e) =>
                {
                    btnHome.Location = new Point(header.Width - btnHome.Width - 16, 10);
                    searchBox.Location = new Point(header.Width - btnHome.Width - searchBox.Width - 28, 12);
                };
            }
            else
            {
                header.Layout += (s, e) => btnHome.Location = new Point(header.Width - btnHome.Width - 16, 10);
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
            return AppTheme.CreateStyledGrid();
        }

        protected Button CreateBtn(string text, Color back, int width = 130)
        {
            return AppTheme.CreateButton(text, back, AppTheme.TextOnPrimary, width);
        }

        protected Panel CreateActionBar(params Button[] buttons)
        {
            var bar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = AppTheme.ActionBarHeight,
                BackColor = AppTheme.BgActionBar,
            };
            bar.Paint += (s, e) =>
            {
                using var pen = new Pen(AppTheme.Border, 1f);
                e.Graphics.DrawLine(pen, 0, 0, bar.Width, 0);
            };
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(16, 11, 0, 11),
                BackColor = Color.Transparent,
            };
            foreach (var b in buttons) flow.Controls.Add(b);
            bar.Controls.Add(flow);
            return bar;
        }
    }
}
