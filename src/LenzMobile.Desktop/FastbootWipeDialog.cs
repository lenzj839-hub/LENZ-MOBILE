using System;
using System.Drawing;
using System.Windows.Forms;

namespace LenzMobile.Desktop
{
    internal sealed class FastbootWipeDialog : Form
    {
        private readonly CheckBox owner = new CheckBox();
        private readonly CheckBox loss = new CheckBox();
        private readonly TextBox phrase = new TextBox();
        public bool OwnerConfirmed { get { return owner.Checked; } }
        public bool DataLossAccepted { get { return loss.Checked; } }
        public string ConfirmationPhrase { get { return phrase.Text; } }

        public FastbootWipeDialog(string serial, string product)
        {
            Text = "Confirm Fastboot Factory Reset";
            Size = new Size(560, 330);
            MinimumSize = new Size(560, 330);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            BackColor = Color.FromArgb(17, 22, 45);
            ForeColor = Color.White;
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 6, BackColor = BackColor };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(layout);
            layout.Controls.Add(new Label { Text = "DEVICE: " + serial + "    PRODUCT: " + product + "\r\nThis permanently erases user data. Google FRP may still require the previously synced account.", Dock = DockStyle.Fill, ForeColor = Color.White }, 0, 0);
            owner.Text = "I own this phone or have explicit permission from its owner.";
            owner.Dock = DockStyle.Fill; owner.ForeColor = Color.White;
            loss.Text = "I understand this will erase user data and have accepted the data loss.";
            loss.Dock = DockStyle.Fill; loss.ForeColor = Color.White;
            layout.Controls.Add(owner, 0, 1); layout.Controls.Add(loss, 0, 2);
            layout.Controls.Add(new Label { Text = "Type ERASE THIS DEVICE to authorize the wipe:", Dock = DockStyle.Fill, ForeColor = Color.White, TextAlign = ContentAlignment.MiddleLeft }, 0, 3);
            phrase.Dock = DockStyle.Fill; layout.Controls.Add(phrase, 0, 4);
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, Width = 100 };
            var confirm = new Button { Text = "WIPE USER DATA", Width = 140, BackColor = Color.Firebrick, ForeColor = Color.White };
            confirm.Click += (s, e) =>
            {
                if (!OwnerConfirmed || !DataLossAccepted || ConfirmationPhrase != "ERASE THIS DEVICE")
                { MessageBox.Show(this, "Both confirmations and the exact phrase are required.", "Confirmation incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                DialogResult = DialogResult.OK; Close();
            };
            buttons.Controls.Add(cancel); buttons.Controls.Add(confirm); layout.Controls.Add(buttons, 0, 5);
            AcceptButton = confirm; CancelButton = cancel;
        }
    }
}