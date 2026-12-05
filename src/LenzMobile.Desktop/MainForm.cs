using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using LenzMobile.Android;

namespace LenzMobile.Desktop
{
    public sealed class MainForm : Form
    {
        private readonly TextBox adbPath = new TextBox();
        private readonly ListBox devices = new ListBox();
        private readonly TextBox log = new TextBox();
        private readonly Label status = new Label();
        private readonly Label deviceBrand = new Label();
        private readonly Label deviceModel = new Label();
        private readonly Label deviceMode = new Label();
        private readonly Label deviceState = new Label();
        private readonly Button scanButton = new Button();
        private readonly Button identifyButton = new Button();
        private readonly Button safetyButton = new Button();
        private readonly Button resetButton = new Button();
        private readonly Button recoveryButton = new Button();
        private readonly Button exportReportButton = new Button();
        private readonly ToolTip tips = new ToolTip();
        private IList<AndroidDevice> detected = new List<AndroidDevice>();
        private IList<UsbInterface> lastUsbInventory = new List<UsbInterface>();

        private readonly Color bg = Color.FromArgb(7, 9, 22);
        private readonly Color panel = Color.FromArgb(15, 19, 42);
        private readonly Color purple = Color.FromArgb(116, 35, 210);
        private readonly Color cyan = Color.FromArgb(0, 174, 235);
        private readonly Color green = Color.FromArgb(0, 170, 105);
        private readonly Color red = Color.FromArgb(190, 35, 55);

        public MainForm()
        {
            Text = "LENZ-MOBILE v1.0.0 | Universal Phone Service Lab";
            MinimumSize = new Size(980, 700);
            Size = new Size(1180, 790);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = bg;
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9F);
            BuildLayout();
            SetStatus("READY  •  Connect a phone using a USB data cable, then scan.");
            AppendLog("LENZ-MOBILE desktop started. Local USB inspection is ready.");
        }

        private void BuildLayout()
        {
            var sidebar = new Panel { Dock = DockStyle.Left, Width = 205, BackColor = Color.FromArgb(5, 7, 19), Padding = new Padding(14) };
            Controls.Add(sidebar);
            var brand = new Label { Text = "◈  LENZ-MOBILE", Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = Color.FromArgb(65, 210, 255), Dock = DockStyle.Top, Height = 62, TextAlign = ContentAlignment.MiddleCenter };
            sidebar.Controls.Add(brand);
            var strap = new Label { Text = "CONNECT  •  IDENTIFY  •  SERVICE", ForeColor = Color.LightGray, Dock = DockStyle.Top, Height = 34, TextAlign = ContentAlignment.TopCenter, Font = new Font("Segoe UI", 7.5F, FontStyle.Bold) };
            sidebar.Controls.Add(strap);
            var nav = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 330, FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Color.Transparent };
            sidebar.Controls.Add(nav);
            AddNav(nav, "⌂   Dashboard", true);
            AddNav(nav, "⚡   Action Centre", false);
            AddNav(nav, "▣   USB Tools", false);
            AddNav(nav, "ⓘ   Device Info", false);
            AddNav(nav, "▦   Brand Coverage", false);
            AddNav(nav, "⚙   Settings", false);
            var sideNote = new Label { Text = "INDEPENDENT WINDOWS TOOL\r\n\r\nWindows 10 x86\r\nWindows 10 / 11 x64\r\n\r\nBontel • itel • Tecno\r\nSamsung • Nokia / HMD\r\nand more model research", Dock = DockStyle.Bottom, Height = 155, ForeColor = Color.FromArgb(170, 184, 215), Font = new Font("Segoe UI", 8.5F), TextAlign = ContentAlignment.MiddleLeft };
            sidebar.Controls.Add(sideNote);

            var main = new Panel { Dock = DockStyle.Fill, BackColor = bg, Padding = new Padding(18, 12, 18, 12), AutoScroll = true };
            Controls.Add(main);
            var header = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = bg };
            main.Controls.Add(header);
            var title = new Label { Text = "LENZ-MOBILE", Font = new Font("Segoe UI", 27, FontStyle.Bold | FontStyle.Italic), ForeColor = Color.White, Location = new Point(4, 2), AutoSize = true };
            header.Controls.Add(title);
            var subtitle = new Label { Text = "Phone reset preparation & USB service workstation", Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(0, 205, 240), Location = new Point(8, 49), AutoSize = true };
            header.Controls.Add(subtitle);
            var slogan = new Label { Text = "ANY BRAND. EXACT MODEL. VERIFIED PROCEDURE.", ForeColor = Color.FromArgb(190, 120, 255), Font = new Font("Segoe UI", 9, FontStyle.Bold), Dock = DockStyle.Right, Width = 310, TextAlign = ContentAlignment.MiddleRight };
            header.Controls.Add(slogan);

            var adbPanel = MakePanel(main, "ANDROID PLATFORM-TOOLS");
            adbPanel.Dock = DockStyle.Top;
            adbPanel.Height = 72;
            adbPanel.Padding = new Padding(12, 27, 12, 8);
            adbPath.Dock = DockStyle.Fill;
            adbPath.BackColor = Color.FromArgb(7, 11, 26);
            adbPath.ForeColor = Color.White;
            adbPath.BorderStyle = BorderStyle.FixedSingle;
            var browse = MakeButton("Browse adb.exe", purple, 132);
            browse.Dock = DockStyle.Right;
            browse.Click += BrowseAdb;
            adbPanel.Controls.Add(adbPath);
            adbPanel.Controls.Add(browse);

            var row = new TableLayoutPanel { Dock = DockStyle.Top, Height = 300, ColumnCount = 2, RowCount = 1, BackColor = bg, Padding = new Padding(0, 12, 0, 6) };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49F));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 51F));
            main.Controls.Add(row);
            var devicePanel = MakePanel(row, "CONNECTED DEVICE");
            devicePanel.Dock = DockStyle.Fill;
            devicePanel.Margin = new Padding(0, 0, 8, 0);
            var details = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 8, 16, 10), BackColor = Color.Transparent };
            devicePanel.Controls.Add(details);
            deviceBrand.Text = "Brand       :  Not identified";
            deviceModel.Text = "Model       :  Not identified";
            deviceMode.Text = "USB Mode :  Waiting for scan";
            deviceState.Text = "Status       :  Not checked";
            AddDetail(details, deviceBrand, 5);
            AddDetail(details, deviceModel, 42);
            AddDetail(details, deviceMode, 79);
            AddDetail(details, deviceState, 116);
            devices.Dock = DockStyle.Bottom;
            devices.Height = 88;
            devices.BackColor = Color.FromArgb(7, 11, 26);
            devices.ForeColor = Color.White;
            devices.BorderStyle = BorderStyle.FixedSingle;
            devices.SelectedIndexChanged += (s, e) => UpdateSelection();
            devicePanel.Controls.Add(devices);

            var actionPanel = MakePanel(row, "⚡  ACTION CENTRE");
            actionPanel.Dock = DockStyle.Fill;
            actionPanel.Margin = new Padding(8, 0, 0, 0);
            var actionStack = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(12, 8, 12, 4), BackColor = Color.Transparent };
            actionPanel.Controls.Add(actionStack);
            scanButton.Text = "1   SCAN USB DEVICES";
            scanButton.Click += async (s, e) => await ScanDevices();
            actionStack.Controls.Add(StyledAction(scanButton, cyan, 45));
            var usb = new Button { Text = "INSPECT WINDOWS USB", Width = 390, Height = 40 };
            StyleButton(usb, Color.FromArgb(36, 76, 145));
            usb.Click += async (s, e) => await InspectUsbHardware();
            actionStack.Controls.Add(usb);
            identifyButton.Text = "2   IDENTIFY SELECTED MODEL";
            identifyButton.Enabled = false;
            identifyButton.Click += async (s, e) => await IdentifySelected();
            actionStack.Controls.Add(StyledAction(identifyButton, purple, 45));
            safetyButton.Text = "3   RUN SAFETY CHECKS";
            safetyButton.Click += (s, e) => RunSafetyChecks();
            actionStack.Controls.Add(StyledAction(safetyButton, green, 45));
            resetButton.Text = "4   FACTORY RESET — NOT AVAILABLE YET";
            resetButton.Enabled = false;
            resetButton.Click += (s, e) => MessageBox.Show(this, "No physical-device reset procedure has been validated and enabled yet. No data has been erased.", "Factory reset unavailable", MessageBoxButtons.OK, MessageBoxIcon.Information);
            actionStack.Controls.Add(StyledAction(resetButton, red, 45));
            tips.SetToolTip(resetButton, "Disabled until an exact model-specific reset procedure is documented and tested.");

            var lower = new TableLayoutPanel { Dock = DockStyle.Top, Height = 235, ColumnCount = 2, RowCount = 1, BackColor = bg, Padding = new Padding(0, 8, 0, 8) };
            lower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 49F));
            lower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 51F));
            main.Controls.Add(lower);
            var quick = MakePanel(lower, "QUICK TOOLS");
            quick.Dock = DockStyle.Fill;
            quick.Margin = new Padding(0, 0, 8, 0);
            var quickFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12, 12, 8, 8), BackColor = Color.Transparent };
            quick.Controls.Add(quickFlow);
            var fastboot = MakeButton("SCAN FASTBOOT", Color.FromArgb(0, 111, 180), 145);
            fastboot.Click += async (s, e) => await ScanFastboot();
            quickFlow.Controls.Add(fastboot);
            exportReportButton.Text = "EXPORT USB REPORT";
            exportReportButton.Enabled = false;
            StyleButton(exportReportButton, green);
            exportReportButton.Width = 145;
            exportReportButton.Click += (s, e) => ExportUsbReport();
            quickFlow.Controls.Add(exportReportButton);
            var coverage = MakeButton("BRAND COVERAGE", Color.FromArgb(165, 91, 24), 145);
            coverage.Click += (s, e) => ShowBrandCoverage();
            quickFlow.Controls.Add(coverage);
            recoveryButton.Text = "REQUEST RECOVERY REBOOT";
            recoveryButton.Enabled = false;
            StyleButton(recoveryButton, Color.FromArgb(87, 47, 150));
            recoveryButton.Width = 145;
            recoveryButton.Click += async (s, e) => await RequestRecovery();
            quickFlow.Controls.Add(recoveryButton);

            var logPanel = MakePanel(lower, "LIVE ACTIVITY LOG");
            logPanel.Dock = DockStyle.Fill;
            logPanel.Margin = new Padding(8, 0, 0, 0);
            log.Multiline = true;
            log.ReadOnly = true;
            log.ScrollBars = ScrollBars.Vertical;
            log.Dock = DockStyle.Fill;
            log.BackColor = Color.FromArgb(5, 8, 22);
            log.ForeColor = Color.FromArgb(160, 230, 180);
            log.BorderStyle = BorderStyle.None;
            log.Font = new Font("Consolas", 8.5F);
            logPanel.Controls.Add(log);

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 38, BackColor = Color.FromArgb(5, 7, 19) };
            Controls.Add(footer);
            status.Dock = DockStyle.Fill;
            status.TextAlign = ContentAlignment.MiddleLeft;
            status.ForeColor = Color.FromArgb(100, 220, 255);
            status.Padding = new Padding(12, 0, 0, 0);
            footer.Controls.Add(status);
        }

        private void AddNav(FlowLayoutPanel nav, string text, bool active)
        {
            var item = new Label { Text = text, Width = 175, Height = 43, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0), ForeColor = Color.White, BackColor = active ? Color.FromArgb(72, 24, 145) : Color.Transparent, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Margin = new Padding(0, 3, 0, 3) };
            nav.Controls.Add(item);
        }

        private Panel MakePanel(Control parent, string caption)
        {
            var p = new Panel { BackColor = panel, Padding = new Padding(12), Margin = new Padding(4) };
            var heading = new Label { Text = caption, Dock = DockStyle.Top, Height = 32, ForeColor = Color.FromArgb(80, 215, 255), Font = new Font("Segoe UI", 10, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            p.Controls.Add(heading);
            parent.Controls.Add(p);
            return p;
        }

        private void AddDetail(Control parent, Label label, int y)
        {
            label.Location = new Point(8, y);
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            label.ForeColor = Color.White;
            parent.Controls.Add(label);
        }

        private Button MakeButton(string text, Color color, int width)
        {
            var b = new Button { Text = text, Width = width, Height = 42 };
            StyleButton(b, color);
            return b;
        }

        private void StyleButton(Button b, Color color)
        {
            b.BackColor = color;
            b.ForeColor = Color.White;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = Color.FromArgb(115, 105, 220);
            b.FlatAppearance.BorderSize = 1;
            b.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.Margin = new Padding(4, 4, 4, 7);
        }

        private Button StyledAction(Button b, Color color, int height)
        {
            b.Width = 390;
            b.Height = height;
            StyleButton(b, color);
            return b;
        }

        private void BrowseAdb(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Title = "Select official Android platform-tools adb.exe", Filter = "ADB executable (adb.exe)|adb.exe|Executable files (*.exe)|*.exe" })
                if (dialog.ShowDialog(this) == DialogResult.OK) adbPath.Text = dialog.FileName;
        }

        private async Task ScanDevices()
        {
            if (!File.Exists(adbPath.Text)) { SetStatus("Select a valid adb.exe first."); return; }
            scanButton.Enabled = false;
            try
            {
                SetStatus("Scanning ADB devices...");
                detected = await Task.Run(() => new AndroidDeviceService(new AdbCommandRunner(adbPath.Text)).ListDevices());
                devices.Items.Clear();
                foreach (var d in detected) devices.Items.Add(d.Serial + " | " + d.State + " | " + (String.IsNullOrWhiteSpace(d.Model) ? "Model unavailable" : d.Model));
                AppendLog("ADB scan complete. Devices found: " + detected.Count);
                SetStatus(detected.Count == 0 ? "No ADB interface detected. Try Inspect Windows USB for other USB modes." : "Select a device, then identify it and run safety checks.");
                UpdateSelection();
            }
            catch (Exception ex) { SetStatus("ADB scan failed: " + ex.Message); AppendLog(ex.ToString()); }
            finally { scanButton.Enabled = true; }
        }

        private async Task InspectUsbHardware()
        {
            try
            {
                SetStatus("Reading Windows USB Plug-and-Play inventory...");
                lastUsbInventory = await Task.Run(() => new UsbDeviceScanner().ListUsbInterfaces());
                exportReportButton.Enabled = lastUsbInventory.Count > 0;
                AppendLog("Windows USB interfaces: " + lastUsbInventory.Count);
                foreach (var item in lastUsbInventory)
                {
                    AppendLog(item.ToString());
                    if (!String.IsNullOrWhiteSpace(item.DeviceId)) AppendLog("ID: " + item.DeviceId);
                }
                SetStatus("USB inventory complete. Detection does not mean a reset method is supported.");
            }
            catch (Exception ex) { SetStatus("USB inspection failed: " + ex.Message); AppendLog(ex.ToString()); }
        }

        private async Task ScanFastboot()
        {
            if (!File.Exists(adbPath.Text)) { SetStatus("Browse to adb.exe first."); return; }
            string fastboot = Path.Combine(Path.GetDirectoryName(adbPath.Text), "fastboot.exe");
            if (!File.Exists(fastboot)) { SetStatus("fastboot.exe was not found beside adb.exe."); return; }
            try
            {
                SetStatus("Checking Fastboot USB mode...");
                var found = await Task.Run(() => new FastbootDeviceService(fastboot).ListDevices());
                AppendLog("Fastboot devices found: " + found.Count);
                foreach (var d in found) AppendLog("Fastboot: " + d.Serial + " | " + d.Details);
                SetStatus(found.Count == 0 ? "No Fastboot device detected." : "Fastboot detected. Inspection only; no unlock or wipe command is sent.");
            }
            catch (Exception ex) { SetStatus("Fastboot scan failed: " + ex.Message); AppendLog(ex.ToString()); }
        }

        private async Task IdentifySelected()
        {
            if (devices.SelectedIndex < 0) return;
            var selected = detected[devices.SelectedIndex];
            if (!selected.IsAuthorized) { SetStatus("Device is not ADB-authorized. Identification is limited to USB fingerprints."); return; }
            identifyButton.Enabled = false;
            try
            {
                var full = await Task.Run(() => new AndroidDeviceService(new AdbCommandRunner(adbPath.Text)).InspectAuthorizedDevice(selected.Serial));
                deviceBrand.Text = "Brand       :  " + full.Manufacturer;
                deviceModel.Text = "Model       :  " + full.Model;
                deviceMode.Text = "USB Mode :  ADB authorized";
                deviceState.Text = "Status       :  " + full.State;
                AppendLog("Identified " + full.Manufacturer + " " + full.Model + " (" + full.Product + ")");
                SetStatus("Device identity read from Android system properties. Verify the physical model before any service action.");
            }
            catch (Exception ex) { SetStatus("Identification failed: " + ex.Message); AppendLog(ex.ToString()); }
            finally { UpdateSelection(); }
        }

        private void RunSafetyChecks()
        {
            if (devices.SelectedIndex < 0)
            {
                SetStatus("No ADB device selected. Inspect USB to collect a hardware fingerprint first.");
                AppendLog("Safety check blocked: no selected ADB device.");
                return;
            }
            var d = detected[devices.SelectedIndex];
            bool authorized = d.IsAuthorized;
            bool modelKnown = !String.IsNullOrWhiteSpace(d.Model);
            AppendLog("SAFETY CHECK — device selected: " + d.Serial);
            AppendLog("ADB authorization: " + (authorized ? "PASS" : "NOT AUTHORIZED"));
            AppendLog("Model reported by ADB: " + (modelKnown ? d.Model : "NOT AVAILABLE"));
            AppendLog("Owner permission and physical model confirmation must be checked by the technician.");
            AppendLog("Reset adapter validation: NOT AVAILABLE in this build.");
            SetStatus(authorized && modelKnown ? "Preflight partial: ADB authorized and model reported. Reset remains disabled pending verified procedure." : "Preflight incomplete. Resolve device authorization and exact model identification first.");
        }

        private async Task RequestRecovery()
        {
            if (devices.SelectedIndex < 0) return;
            var d = detected[devices.SelectedIndex];
            if (!d.IsAuthorized) return;
            var answer = MessageBox.Show(this, "Request standard recovery reboot for this authorized device? This does NOT erase data. Continue only with owner permission.", "Confirm recovery reboot", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;
            recoveryButton.Enabled = false;
            try
            {
                await Task.Run(() => new AndroidDeviceService(new AdbCommandRunner(adbPath.Text)).RebootToRecovery(d.Serial));
                AppendLog("Recovery reboot requested. No wipe command was sent.");
                SetStatus("Recovery reboot request sent. This build does not perform factory reset.");
            }
            catch (Exception ex) { SetStatus("Recovery request failed: " + ex.Message); AppendLog(ex.ToString()); }
            finally { UpdateSelection(); }
        }

        private void UpdateSelection()
        {
            bool selected = devices.SelectedIndex >= 0 && devices.SelectedIndex < detected.Count;
            bool authorized = selected && detected[devices.SelectedIndex].IsAuthorized;
            recoveryButton.Enabled = authorized;
            identifyButton.Enabled = authorized && File.Exists(adbPath.Text);
            if (selected)
            {
                var d = detected[devices.SelectedIndex];
                deviceBrand.Text = "Brand       :  " + (String.IsNullOrWhiteSpace(d.Manufacturer) ? "Not reported" : d.Manufacturer);
                deviceModel.Text = "Model       :  " + (String.IsNullOrWhiteSpace(d.Model) ? "Not reported" : d.Model);
                deviceMode.Text = "USB Mode :  ADB";
                deviceState.Text = "Status       :  " + d.State;
            }
        }

        private void ExportUsbReport()
        {
            if (lastUsbInventory.Count == 0) return;
            using (var dialog = new SaveFileDialog { Title = "Save USB fingerprint report", Filter = "JSON report (*.json)|*.json", FileName = "lenz-mobile-usb-report.json" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    UsbFingerprintReport.SaveJson(dialog.FileName, lastUsbInventory);
                    AppendLog("USB report saved: " + dialog.FileName);
                    SetStatus("USB fingerprint report exported.");
                }
                catch (Exception ex) { SetStatus("Report export failed: " + ex.Message); }
            }
        }

        private void ShowBrandCoverage()
        {
            AppendLog("=== BRAND COVERAGE / RESEARCH TARGETS ===");
            foreach (var item in DeviceSupportCatalog.GetCoverageRoadmap())
                AppendLog(item.Brand + " | " + item.DeviceCategory + " | " + item.DetectionState);
            SetStatus("Brand coverage list written to activity log. Exact-model support still requires validation.");
        }

        private void SetStatus(string message) { status.Text = "●  " + message; }
        private void AppendLog(string message) { log.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "]  " + message + Environment.NewLine); }
    }
}
