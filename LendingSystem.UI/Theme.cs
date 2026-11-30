using System.Drawing;
using System.Windows.Forms;

namespace LendingSystem.UI
{
    internal static class Theme
    {
        internal static readonly Color Navy = Color.FromArgb(20, 42, 61);
        internal static readonly Color Canvas = Color.FromArgb(245, 247, 249);
        internal static readonly Color Ink = Color.FromArgb(35, 48, 60);
        internal static readonly Color Muted = Color.FromArgb(111, 126, 139);
        internal static readonly Color Accent = Color.FromArgb(20, 132, 113);
        internal static readonly Color Danger = Color.FromArgb(178, 55, 55);
        internal static readonly Font LabelFont = new Font("Segoe UI", 9, FontStyle.Bold);

        internal static Button Button(string text, bool primary)
        {
            return new Button
            {
                Text = text,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = primary ? Accent : Color.White,
                ForeColor = primary ? Color.White : Ink,
                FlatAppearance = { BorderSize = primary ? 0 : 1, BorderColor = Color.FromArgb(215, 222, 227) }
            };
        }
    }
}
