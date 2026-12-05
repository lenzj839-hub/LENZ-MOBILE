using System;
using System.Drawing;
using System.Windows.Forms;

namespace LenzMobile.Desktop
{
    /// <summary>Owner-facing confirmation for the official Android recovery reset route.</summary>
    public sealed class GuidedResetDialog : Form
    {
        private readonly CheckBox owner = new CheckBox();
        private readonly CheckBox model = new CheckBox();
        private readonly CheckBox backup = new CheckBox();
        private readonly CheckBox account = new CheckBox();
        private readonly CheckBox power = new CheckBox();
        private readonly CheckBox cable = new CheckBox();
        private readonly CheckBox consequences = new CheckBox();
        private readonly TextBox phrase = new TextBox();
        private readonly Button start = new Button();

        public GuidedResetDialog(string manufacturer, string modelName, string serial)
        {
            Text = "LENZ-MOBILE | Owner-authorized reset";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(610, 620);
            MinimumSize = new Size(560, 580);
            BackColor = Color.FromArgb(12, 15, 32);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 1, RowCount = 5, BackColor = BackColor };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            Controls.Add(layout);

            var heading = new Label { Text = "START FACTORY RESET WORKFLOW", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(70, 210, 255), Font = new Font("Segoe UI", 15, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            layout.Controls.Add(heading, 0, 0);

            var identity = new Label
            {
                Text = "Connected device: " + Safe(manufacturer) + " " + Safe(modelName) + "\r\nADB serial: " + Safe(serial) + "\r\nThe phone will be sent to its official recovery screen. The wipe is confirmed on the phone.",
                Dock = DockStyle.Fill, ForeColor = Color.Gainsboro, BackColor = Color.FromArgb(22, 29, 56), Padding = new Padding(10), TextAlign = ContentAlignment.MiddleLeft
            };
            layout.Controls.Add(identity, 0, 1);

            var checks = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = BackColor, Padding = new Padding(4, 8, 4, 4) };
            AddCheck(checks, owner, "I own this phone or have explicit permission to service it.");
            AddCheck(checks, model, "I physically checked and confirmed the exact phone/model shown above.");
            AddCheck(checks, backup, "I backed up what I need, or I accept permanent loss of local data.");
            AddCheck(checks, account, "I know the Google account previously synced to this phone, or FRP does not apply.");
            AddCheck(checks, power, "The phone has sufficient battery and stable power.");
            AddCheck(checks, cable, "I am using a reliable USB data cable and connection.");
            AddCheck(checks, consequences, "I understand the wipe is irreversible and does not remove Google FRP or other anti-theft locks.");
            layout.Controls.Add(checks, 0, 2);

            var phrasePanel = new Panel { Dock = DockStyle.Fill, BackColor = BackColor };
            var phraseLabel = new Label { Text = "Type ERASE THIS DEVICE to confirm:", Dock = DockStyle.Top, Height = 25, ForeColor = Color.White };
            phrase.Dock = DockStyle.Bottom;
            phrase.BackColor = Color.FromArgb(5, 8, 21);
            phrase.ForeColor = Color.White;
            phrase.BorderStyle = BorderStyle.FixedSingle;
            phrasePanel.Controls.Add(phrase);
            phrasePanel.Controls.Add(phraseLabel);
            layout.Controls.Add(phrasePanel, 0, 3);

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, BackColor = BackColor };
            start.Text = "CONFIRM & CONTINUE TO RECOVERY";
            start.Width = 245;
            start.Height = 36;
            start.BackColor = Color.FromArgb(0, 145, 112);
            start.ForeColor = Color.White;
            start.FlatStyle = FlatStyle.Flat;
            start.Click += (s, e) =>
            {
                if (!AllConfirmed || !string.Equals(phrase.Text.Trim(), "ERASE THIS DEVICE", StringComparison.Ordinal))
                {
                    MessageBox.Show(this, "Complete every safety check and type the exact confirmation phrase.", "Confirmation incomplete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            };
            var cancel = new Button { Text = "CANCEL", Width = 95, Height = 36, DialogResult = DialogResult.Cancel, BackColor = Color.FromArgb(54, 62, 88), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            buttons.Controls.Add(start);
            buttons.Controls.Add(cancel);
            layout.Controls.Add(buttons, 0, 4);
            AcceptButton = start;
            CancelButton = cancel;
        }

        public bool AllConfirmed
        {
            get { return owner.Checked && model.Checked && backup.Checked && account.Checked && power.Checked && cable.Checked && consequences.Checked; }
        }

        private static void AddCheck(FlowLayoutPanel panel, CheckBox box, string caption)
        {
            box.Text = caption;
            box.AutoSize = false;
            box.Width = 520;
            box.Height = 38;
            box.ForeColor = Color.White;
            box.Margin = new Padding(3, 3, 3, 3);
            panel.Controls.Add(box);
        }

        private static string Safe(string value) { return String.IsNullOrWhiteSpace(value) ? "Unknown" : value; }
    }
}