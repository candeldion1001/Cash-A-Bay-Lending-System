using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LendingSystem.UI
{
    // Shared by the designer forms, the collections workspace and the staff dialogs.
    public class LendingGrid : DataGridView
    {
        private static readonly Font BodyFont = new Font("Segoe UI", 9.5f);
        private static readonly Font StatusFont = new Font("Segoe UI Semibold", 9f);
        private static readonly Color Stripe = Color.FromArgb(240, 245, 249);
        private static readonly Color Header = Color.FromArgb(224, 234, 241);

        public LendingGrid()
        {
            DoubleBuffered = true;
            BorderStyle = BorderStyle.None;
            CellBorderStyle = DataGridViewCellBorderStyle.None;
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            ColumnHeadersHeight = Math.Max(40, Theme.LabelFont.Height * 2 + 6);
            RowTemplate.Height = Math.Max(38, BodyFont.Height * 2 + 4);
            RowTemplate.MinimumHeight = RowTemplate.Height;
            AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            DefaultCellStyle.Font = BodyFont;
            DefaultCellStyle.Padding = new Padding(8, 0, 6, 0);
            ColumnHeadersDefaultCellStyle.Font = Theme.LabelFont;
            ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 4, 0);

            if (SystemInformation.HighContrast) return;

            BackgroundColor = Color.White;
            DefaultCellStyle.BackColor = Color.White;
            DefaultCellStyle.ForeColor = Theme.Ink;
            DefaultCellStyle.SelectionBackColor = Color.FromArgb(198, 235, 227);
            DefaultCellStyle.SelectionForeColor = Color.FromArgb(10, 64, 59);
            AlternatingRowsDefaultCellStyle.BackColor = Stripe;
            EnableHeadersVisualStyles = false;
            foreach (var style in new[] { ColumnHeadersDefaultCellStyle, RowHeadersDefaultCellStyle })
            {
                style.BackColor = style.SelectionBackColor = Header;
                style.ForeColor = style.SelectionForeColor = Theme.Navy;
            }
        }

        // Reports and audit logs bind different columns on each load. Give long
        // text and references more of the available width than counts and dates.
        protected override void OnColumnAdded(DataGridViewColumnEventArgs e)
        {
            var column = e.Column;
            if (AutoGenerateColumns && DataSource != null && !string.IsNullOrEmpty(column.DataPropertyName))
            {
                switch (column.DataPropertyName)
                {
                    case "Loan": case "Borrower": case "Profile": case "subject_id":
                        column.FillWeight = 180F;
                        break;
                    case "Customer": case "Product": case "Status": case "Receipt":
                        column.FillWeight = 150F;
                        break;
                    case "Reason": case "details":
                        column.FillWeight = 220F;
                        break;
                }
            }
            base.OnColumnAdded(e);
        }

        // WinForms alternates by physical row index, including hidden search results.
        internal void RefreshVisibleStripes()
        {
            if (SystemInformation.HighContrast) return;
            int visible = 0;
            foreach (DataGridViewRow row in Rows)
            {
                if (!row.Visible) continue;
                row.DefaultCellStyle.BackColor = visible % 2 == row.Index % 2
                    ? Color.Empty : (visible % 2 == 0 ? Color.White : Stripe);
                visible++;
            }
        }

        protected override void OnSorted(EventArgs e)
        {
            base.OnSorted(e);
            if (Rows.GetRowCount(DataGridViewElementStates.Visible) != Rows.Count)
                RefreshVisibleStripes();
        }

        protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
        {
            base.OnCellPainting(e);
            if (e.Handled || e.RowIndex < 0 || e.ColumnIndex < 0 || SystemInformation.HighContrast ||
                !string.Equals(Columns[e.ColumnIndex].HeaderText, "Status", StringComparison.OrdinalIgnoreCase))
                return;

            var text = e.FormattedValue as string;
            if (string.IsNullOrWhiteSpace(text)) return;

            Color fill, ink;
            switch (text)
            {
                case "Overdue": case "Rejected": case "Needs Attention":
                    fill = Color.FromArgb(255, 227, 228); ink = Color.FromArgb(156, 35, 52); break;
                case "Paid": case "Active": case "Approved": case "Current": case "Paid off":
                    fill = Color.FromArgb(211, 244, 231); ink = Color.FromArgb(8, 99, 75); break;
                case "Due": case "Partially Paid": case "Pending": case "Pending Level 2 Approval":
                    fill = Color.FromArgb(255, 239, 203); ink = Color.FromArgb(130, 76, 4); break;
                case "Upcoming": case "Under Review": case "Approved with Conditions":
                    fill = Color.FromArgb(221, 235, 255); ink = Color.FromArgb(32, 78, 144); break;
                default:
                    fill = Color.FromArgb(229, 234, 240); ink = Color.FromArgb(62, 79, 99); break;
            }

            var cell = e.CellBounds;
            var flags = TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
            var size = TextRenderer.MeasureText(e.Graphics, text, StatusFont, Size.Empty, flags);
            int height = size.Height + 8;
            int width = size.Width + 20;
            // Let long approval labels wrap instead of clipping them in a badge.
            if (width + 12 > cell.Width || height > cell.Height)
            {
                e.CellStyle.WrapMode = DataGridViewTriState.True;
                e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = ink;
                return;
            }

            e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.ContentForeground);
            var bounds = new Rectangle(cell.Left + 8, cell.Top + (cell.Height - height) / 2, width, height);
            using (var path = new GraphicsPath())
            using (var brush = new SolidBrush(fill))
            {
                path.AddArc(bounds.Left, bounds.Top, height, height, 90, 180);
                path.AddArc(bounds.Right - height, bounds.Top, height, height, 270, 180);
                path.CloseFigure();
                var smoothing = e.Graphics.SmoothingMode;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.FillPath(brush, path);
                e.Graphics.SmoothingMode = smoothing;
            }
            TextRenderer.DrawText(e.Graphics, text, StatusFont, bounds, ink,
                flags | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping);
            e.Handled = true;
        }
    }
}
