using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.UI
{
    public sealed class CheckedComboBox : UserControl
    {
        private readonly TextBox displayBox;
        private readonly Button dropButton;
        private readonly CheckedListBox checkedList;
        private readonly ToolStripControlHost listHost;
        private readonly ToolStripDropDown dropDown;

        public CheckedComboBox()
        {
            Height = 30;
            MinimumSize = new System.Drawing.Size(180, 28);
            displayBox = new TextBox { ReadOnly = true, Dock = DockStyle.Fill, TabStop = false };
            dropButton = new Button { Text = "▾", Dock = DockStyle.Right, Width = 30, TabStop = false };
            checkedList = new CheckedListBox
            {
                CheckOnClick = true,
                BorderStyle = BorderStyle.None,
                IntegralHeight = false,
                Dock = DockStyle.None,
                Font = new System.Drawing.Font("Segoe UI", 9F)
            };

            listHost = new ToolStripControlHost(checkedList)
            {
                AutoSize = false,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                Size = new System.Drawing.Size(300, 80)
            };
            dropDown = new ToolStripDropDown { Padding = Padding.Empty, AutoSize = false };
            dropDown.Items.Add(listHost);
            Controls.Add(displayBox);
            Controls.Add(dropButton);
            dropButton.Click += ToggleDropDown;
            displayBox.Click += ToggleDropDown;
            checkedList.ItemCheck += CheckedList_ItemCheck;
            SetItems(new string[0]);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) dropDown.Dispose();
            base.Dispose(disposing);
        }

        public void SetItems(IEnumerable<string> items, IEnumerable<string> checkedItems = null)
        {
            var selected = new HashSet<string>(checkedItems ?? Enumerable.Empty<string>(), StringComparer.OrdinalIgnoreCase);
            checkedList.Items.Clear();
            foreach (var item in (items ?? Enumerable.Empty<string>()).Where(x => !String.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var index = checkedList.Items.Add(item);
                if (selected.Contains(item)) checkedList.SetItemChecked(index, true);
            }
            dropButton.Enabled = checkedList.Items.Count > 0;
            ResizeDropDown();
            RefreshDisplay();
        }

        public IList<string> GetCheckedItems()
        {
            return checkedList.CheckedItems.Cast<object>().Select(item => Convert.ToString(item)).ToList();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ResizeDropDown();
        }

        private void ResizeDropDown()
        {
            if (listHost == null || dropDown == null) return;
            var width = Math.Min(640, Math.Max(220, Width));
            var height = Math.Min(240, Math.Max(64, checkedList.Items.Count * 24 + 8));
            var size = new System.Drawing.Size(width, height);
            checkedList.Size = size;
            listHost.Size = size;
            dropDown.Size = size;
        }

        private void ToggleDropDown(object sender, EventArgs e)
        {
            if (checkedList.Items.Count == 0) return;
            if (dropDown.Visible) dropDown.Close();
            else
            {
                ResizeDropDown();
                dropDown.Show(this, new System.Drawing.Point(0, Height));
            }
        }

        private void CheckedList_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (IsHandleCreated) BeginInvoke((MethodInvoker)RefreshDisplay);
        }

        private void RefreshDisplay()
        {
            if (checkedList.Items.Count == 0)
            {
                displayBox.Text = "No required documents available";
                return;
            }
            var selected = GetCheckedItems();
            displayBox.Text = selected.Count == 0 ? "Select documents you can provide" : String.Join(", ", selected);
        }
    }
}
