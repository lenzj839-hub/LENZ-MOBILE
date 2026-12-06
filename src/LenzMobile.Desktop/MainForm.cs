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
        private readonly Button availabilityButton = new Button();
        private readonly Button resetButton = new Button();
        private readonly Button recoveryButton = new Button();
        private readonly Button fastbootWipeButton = new Button();
        private readonly Button installApkButton = new Button();
        private readonly Button verifyFirmwareButton = new Button();
        private readonly Button exportReportButton = new Button();
        private readonly ToolTip tips = new ToolTip();
        private IList<AndroidDevice> detected = new List<AndroidDevice>();
        private IList<UsbInterface> lastUsbInventory = new List<UsbInterface>();
        private Panel mainViewport;
        private Panel deviceSection;
        private Panel actionSection;
        private Panel quickSection;
        private Panel logSection;

        private readonly Color bg = Color.FromArgb(8, 10, 24);
        private readonly Color sidebarColor = Color.FromArgb(5, 7, 18);
        private readonly Color panelColor = Color.FromArgb(17, 22, 45);
        private readonly Color cyan = Color.FromArgb(0, 178, 230);
        private readonly Color purple = Color.FromArgb(112, 54, 205);
        private readonly Color green = Color.FromArgb(0, 160, 112);
        private readonly Color red = Color.FromArgb(177, 49, 67);
        private readonly Color textColor = Color.FromArgb(235, 240, 255);
        private readonly Color muted = Color.FromArgb(160, 174, 205);

        public MainForm()
        {
            Text = "LENZ-MOBILE | Phone Service Workstation";
            MinimumSize = new Size(700, 420);
            Size = new Size(1180, 740);
            WindowState = FormWindowState.Maximized;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = bg;
            ForeColor = textColor;
            Font = new Font("Segoe UI", 9F);
            AutoScaleMode = AutoScaleMode.Font;
            BuildLayout();
            SetStatus("READY  •  Connect a phone using a USB data cable, then scan.");
            AppendLog("LENZ-MOBILE desktop started. USB and ADB inspection is ready.");
        }

        private void BuildLayout()
        {
            var shell = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = bg, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty, Padding = Padding.Empty };
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 178));
            shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(shell);

            var sidebar = BuildSidebar();
            shell.Controls.Add(sidebar, 0, 0);

            mainViewport = new Panel { Dock = DockStyle.Fill, BackColor = bg, Padding = new Padding(10, 6, 10, 6), AutoScroll = true };
            shell.Controls.Add(mainViewport, 1, 0);

            var content = new TableLayoutPanel { Dock = DockStyle.Top, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, AutoSize = false, BackColor = bg, ColumnCount = 1, RowCount = 4, Margin = Padding.Empty, Padding = Padding.Empty, MinimumSize = new Size(0, 680) };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            content.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 56));
            content.RowStyles.Add(new RowStyle(SizeType.Percent, 44));
            mainViewport.Controls.Add(content);
            Action resizeContent = delegate { content.Width = Math.Max(0, mainViewport.ClientSize.Width); content.Height = Math.Max(680, mainViewport.ClientSize.Height); mainViewport.AutoScrollMinSize = new Size(0, content.Height); };
            mainViewport.Resize += (s, e) => resizeContent();
            resizeContent();

            content.Controls.Add(BuildHeader(), 0, 0);
            content.Controls.Add(BuildAdbPicker(), 0, 1);
            content.Controls.Add(BuildMainRow(), 0, 2);
            content.Controls.Add(BuildBottomRow(), 0, 3);

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 34, BackColor = sidebarColor };
            status.Dock = DockStyle.Fill;
            status.TextAlign = ContentAlignment.MiddleLeft;
            status.ForeColor = Color.FromArgb(105, 220, 255);
            status.Padding = new Padding(12, 0, 0, 0);
            footer.Controls.Add(status);
            Controls.Add(footer);
            footer.BringToFront();
        }

        private Control BuildSidebar()
        {
            var side = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = sidebarColor, Padding = new Padding(12, 16, 12, 12), ColumnCount = 1, RowCount = 4 };
            side.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            side.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            side.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            side.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            side.RowStyles.Add(new RowStyle(SizeType.Absolute, 132));

            var brand = new Label { Text = "◈ LENZ-MOBILE", Dock = DockStyle.Fill, ForeColor = Color.FromArgb(70, 210, 255), Font = new Font("Segoe UI", 16, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
            side.Controls.Add(brand, 0, 0);
            var strap = new Label { Text = "CONNECT  •  IDENTIFY  •  SERVICE", Dock = DockStyle.Fill, ForeColor = muted, Font = new Font("Segoe UI", 7.5F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
            side.Controls.Add(strap, 0, 1);

            var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, BackColor = sidebarColor, Padding = new Padding(0, 12, 0, 0) };
            side.Controls.Add(nav, 0, 2);
            AddNav(nav, "⌂   Dashboard", delegate { mainViewport.AutoScrollPosition = new Point(0, 0); SetStatus("Dashboard"); });
            AddNav(nav, "⚡   Action Centre", delegate { ScrollTo(actionSection); });
            AddNav(nav, "▣   USB Tools", delegate { ScrollTo(quickSection); });
            AddNav(nav, "ⓘ   Device Info", delegate { ScrollTo(deviceSection); });
            AddNav(nav, "▦   Brand Coverage", delegate { ShowBrandCoverage(); ScrollTo(logSection); });
            AddNav(nav, "⚙   Settings", delegate { ShowSettings(); });

            var note = new Label
            {
                Text = "INDEPENDENT WINDOWS TOOL\r\n\r\nWindows 10 x86\r\nWindows 10 / 11 x64\r\n\r\nBontel • itel • Tecno\r\nSamsung • Nokia / HMD\r\nExact-model support is verified separately.",
                Dock = DockStyle.Fill, ForeColor = muted, Font = new Font("Segoe UI", 8.2F), TextAlign = ContentAlignment.MiddleLeft
            };
            side.Controls.Add(note, 0, 3);
            return side;
        }

        private void AddNav(FlowLayoutPanel nav, string caption, Action action)
        {
            var button = new Button { Text = caption, Width = 145, Height = 42, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0), BackColor = sidebarColor, ForeColor = textColor, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(0, 3, 0, 3), Anchor = AnchorStyles.Left | AnchorStyles.Right };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 35, 85);
            button.Click += (s, e) => action();
            nav.Controls.Add(button);
            nav.Resize += (s, e) => button.Width = Math.Max(100, nav.ClientSize.Width - button.Margin.Horizontal - 4);
        }

        private Control BuildHeader()
        {
            var header = new Panel { Dock = DockStyle.Fill, BackColor = bg };
            var title = new Label { Text = "LENZ-MOBILE", Font = new Font("Segoe UI", 25, FontStyle.Bold), ForeColor = textColor, Location = new Point(2, 0), AutoSize = true };
            var subtitle = new Label { Text = "Phone diagnostics, reset preparation & USB service workstation", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = cyan, Location = new Point(5, 43), AutoSize = true };
            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            return header;
        }

        private Control BuildAdbPicker()
        {
            Panel body;
            var section = CreateSection("ANDROID PLATFORM-TOOLS  •  OPTIONAL FOR USB INVENTORY", out body);
            section.Dock = DockStyle.Fill;
            var line = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(10, 5, 10, 5), BackColor = panelColor };
            line.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            line.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
            adbPath.Dock = DockStyle.Fill;
            adbPath.BackColor = Color.FromArgb(7, 11, 26);
            adbPath.ForeColor = textColor;
            adbPath.BorderStyle = BorderStyle.FixedSingle;
            adbPath.Margin = new Padding(2, 4, 8, 4);
            var browse = MakeButton("BROWSE adb.exe", purple);
            browse.Dock = DockStyle.Fill;
            browse.Margin = new Padding(2, 3, 2, 3);
            browse.Click += BrowseAdb;
            line.Controls.Add(adbPath, 0, 0);
            line.Controls.Add(browse, 1, 0);
            body.Controls.Add(line);
            return section;
        }

        private Control BuildMainRow()
        {
            var row = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = bg, Padding = new Padding(0, 4, 0, 4), Margin = Padding.Empty };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            Panel deviceBody;
            deviceSection = CreateSection("CONNECTED DEVICE", out deviceBody);
            deviceSection.Dock = DockStyle.Fill;
            deviceSection.Margin = new Padding(0, 0, 7, 0);
            var info = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(12, 6, 12, 8), BackColor = panelColor };
            info.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 4; i++) info.RowStyles.Add(new RowStyle(SizeType.Absolute, 29));
            info.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            ConfigureDetail(deviceBrand, "Brand       :  Not identified");
            ConfigureDetail(deviceModel, "Model       :  Not identified");
            ConfigureDetail(deviceMode, "USB Mode :  Waiting for scan");
            ConfigureDetail(deviceState, "Status       :  Not checked");
            info.Controls.Add(deviceBrand, 0, 0);
            info.Controls.Add(deviceModel, 0, 1);
            info.Controls.Add(deviceMode, 0, 2);
            info.Controls.Add(deviceState, 0, 3);
            devices.Dock = DockStyle.Fill;
            devices.BackColor = Color.FromArgb(7, 11, 26);
            devices.ForeColor = textColor;
            devices.BorderStyle = BorderStyle.FixedSingle;
            devices.IntegralHeight = false;
            devices.SelectedIndexChanged += (s, e) => UpdateSelection();
            info.Controls.Add(devices, 0, 4);
            deviceBody.Controls.Add(info);
            row.Controls.Add(deviceSection, 0, 0);

            Panel actionBody;
            actionSection = CreateSection("⚡  ACTION CENTRE", out actionBody);
            actionSection.Dock = DockStyle.Fill;
            actionSection.Margin = new Padding(7, 0, 0, 0);
            var actions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 9, Padding = new Padding(12, 5, 12, 8), BackColor = panelColor };
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 9; i++) actions.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1111F));
            scanButton.Text = "1   SCAN ADB DEVICES";
            scanButton.Click += async (s, e) => await ScanDevices();
            AddAction(actions, scanButton, cyan, 0);
            var usbButton = new Button { Text = "INSPECT WINDOWS USB" };
            usbButton.Click += async (s, e) => await InspectUsbHardware();
            AddAction(actions, usbButton, Color.FromArgb(40, 91, 166), 1);
            identifyButton.Text = "2   IDENTIFY SELECTED MODEL";
            identifyButton.Enabled = false;
            identifyButton.Click += async (s, e) => await IdentifySelected();
            AddAction(actions, identifyButton, purple, 2);
            safetyButton.Text = "3   RUN SAFETY CHECKS";
            safetyButton.Click += (s, e) => RunSafetyChecks();
            AddAction(actions, safetyButton, green, 3);
            availabilityButton.Text = "4   CHECK FACTORY RESET AVAILABILITY";
            availabilityButton.Enabled = false;
            availabilityButton.Click += (s, e) => CheckResetAvailability();
            AddAction(actions, availabilityButton, Color.FromArgb(0, 116, 132), 4);
            resetButton.Text = "5   START GUIDED FACTORY RESET";
            resetButton.Enabled = false;
            resetButton.Click += async (s, e) => await StartGuidedReset();
            AddAction(actions, resetButton, red, 5);
            tips.SetToolTip(resetButton, "Only starts a documented route available for the current connection. Owner must complete and confirm recovery wipe on the phone.");
            fastbootWipeButton.Text = "6   WIPE VIA UNLOCKED FASTBOOT";
            fastbootWipeButton.Click += async (s, e) => await StartFastbootWipe();
            AddAction(actions, fastbootWipeButton, Color.FromArgb(170, 62, 45), 6);
            tips.SetToolTip(fastbootWipeButton, "Destructive: only proceeds when fastboot positively reports the bootloader is already unlocked and the owner confirms.");
            installApkButton.Text = "7   INSTALL / UPDATE APK";
            installApkButton.Click += async (s, e) => await InstallApkToSelectedDevice();
            AddAction(actions, installApkButton, Color.FromArgb(44, 125, 92), 7);
            tips.SetToolTip(installApkButton, "Installs a selected APK only to the selected, already-authorized ADB device. Android package/signature checks remain enabled.");
            verifyFirmwareButton.Text = "8   VERIFY FIRMWARE PACKAGE";
            verifyFirmwareButton.Click += (s, e) => VerifyFirmwareForSelectedDevice();
            AddAction(actions, verifyFirmwareButton, Color.FromArgb(110, 82, 158), 8);
            tips.SetToolTip(verifyFirmwareButton, "Checks exact model text and SHA-256 against a checksum you obtained from the official manufacturer source. Does not flash firmware.");
            actionBody.Controls.Add(actions);
            row.Controls.Add(actionSection, 1, 0);
            return row;
        }

        private Control BuildBottomRow()
        {
            var row = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = bg, Padding = new Padding(0, 2, 0, 0), Margin = Padding.Empty };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            Panel quickBody;
            quickSection = CreateSection("QUICK TOOLS", out quickBody);
            quickSection.Dock = DockStyle.Fill;
            quickSection.Margin = new Padding(0, 0, 7, 0);
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Padding = new Padding(8), BackColor = panelColor };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            var fastboot = MakeButton("SCAN FASTBOOT", Color.FromArgb(0, 111, 180));
            fastboot.Click += async (s, e) => await ScanFastboot();
            grid.Controls.Add(fastboot, 0, 0);
            exportReportButton.Text = "EXPORT USB REPORT";
            exportReportButton.Enabled = false;
            exportReportButton.Click += (s, e) => ExportUsbReport();
            StyleButton(exportReportButton, green);
            grid.Controls.Add(exportReportButton, 1, 0);
            var coverage = MakeButton("BRAND COVERAGE", Color.FromArgb(142, 77, 30));
            coverage.Click += (s, e) => { ShowBrandCoverage(); ScrollTo(logSection); };
            grid.Controls.Add(coverage, 0, 1);
            recoveryButton.Text = "REQUEST RECOVERY REBOOT";
            recoveryButton.Enabled = false;
            recoveryButton.Click += async (s, e) => await RequestRecovery();
            StyleButton(recoveryButton, purple);
            tips.SetToolTip(recoveryButton, "Only available for an already-authorized ADB device. This does not erase data.");
            grid.Controls.Add(recoveryButton, 1, 1);
            quickBody.Controls.Add(grid);
            row.Controls.Add(quickSection, 0, 0);

            Panel logBody;
            logSection = CreateSection("LIVE ACTIVITY LOG", out logBody);
            logSection.Dock = DockStyle.Fill;
            logSection.Margin = new Padding(7, 0, 0, 0);
            log.Multiline = true;
            log.ReadOnly = true;
            log.WordWrap = true;
            log.ScrollBars = ScrollBars.Vertical;
            log.Dock = DockStyle.Fill;
            log.BackColor = Color.FromArgb(5, 8, 21);
            log.ForeColor = Color.FromArgb(155, 230, 185);
            log.BorderStyle = BorderStyle.None;
            log.Font = new Font("Consolas", 8.5F);
            logBody.Controls.Add(log);
            row.Controls.Add(logSection, 1, 0);
            return row;
        }

        private Panel CreateSection(string caption, out Panel body)
        {
            var section = new Panel { BackColor = panelColor, Padding = new Padding(10), Margin = new Padding(4) };
            var heading = new Label { Text = caption, Dock = DockStyle.Top, Height = 31, ForeColor = Color.FromArgb(75, 215, 255), Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
            body = new Panel { Dock = DockStyle.Fill, BackColor = panelColor, Margin = Padding.Empty };
            section.Controls.Add(body);
            section.Controls.Add(heading);
            return section;
        }

        private void ConfigureDetail(Label label, string value)
        {
            label.Text = value;
            label.Dock = DockStyle.Fill;
            label.AutoEllipsis = true;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label.ForeColor = textColor;
            label.Margin = Padding.Empty;
        }

        private void AddAction(TableLayoutPanel table, Button button, Color color, int row)
        {
            StyleButton(button, color);
            button.Dock = DockStyle.Fill;
            button.Margin = new Padding(3, 4, 3, 4);
            table.Controls.Add(button, 0, row);
        }

        private Button MakeButton(string caption, Color color)
        {
            var button = new Button { Text = caption };
            StyleButton(button, color);
            return button;
        }

        private void StyleButton(Button button, Color color)
        {
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(87, 103, 160);
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(color, 0.12f);
            button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
        }

        private void ScrollTo(Control target)
        {
            if (target == null || mainViewport == null) return;
            mainViewport.ScrollControlIntoView(target);
            SetStatus("Opened " + target.AccessibleName + ".");
        }

        private void BrowseAdb(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Title = "Select official Android platform-tools adb.exe", Filter = "ADB executable (adb.exe)|adb.exe|Executable files (*.exe)|*.exe" })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    adbPath.Text = dialog.FileName;
                    AppendLog("ADB path selected: " + dialog.FileName);
                    UpdateSelection();
                }
            }
        }

        private async Task ScanDevices()
        {
            if (!File.Exists(adbPath.Text)) { SetStatus("Select a valid adb.exe first. USB inventory works without it."); return; }
            scanButton.Enabled = false;
            try
            {
                SetStatus("Scanning ADB devices...");
                detected = await Task.Run(() => new AndroidDeviceService(new AdbCommandRunner(adbPath.Text)).ListDevices());
                devices.Items.Clear();
                foreach (var d in detected)
                {
                    string maker = String.IsNullOrWhiteSpace(d.Manufacturer) ? "Manufacturer unknown" : d.Manufacturer;
                    string model = String.IsNullOrWhiteSpace(d.Model) ? "Model unavailable" : d.Model;
                    devices.Items.Add(d.Serial + " | " + d.State + " | " + maker + " " + model);
                    AppendLog("ADB device: " + maker + " | " + model + " | " + d.State);
                }
                AppendLog("Manufacturer-neutral ADB scan complete. Devices found: " + detected.Count);
                SetStatus(detected.Count == 0 ? "No ADB interface detected. Use Inspect Windows USB for other connection modes." : "Select a device, then identify it and run safety checks.");
                if (devices.Items.Count > 0) devices.SelectedIndex = 0;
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
                AppendLog("Windows USB interfaces found: " + lastUsbInventory.Count);
                foreach (var item in lastUsbInventory)
                {
                    AppendLog(item.ToString());
                    if (!String.IsNullOrWhiteSpace(item.DeviceId)) AppendLog("Hardware ID: " + item.DeviceId);
                }
                SetStatus("USB inventory complete. A detected interface does not prove reset support.");
            }
            catch (Exception ex) { SetStatus("USB inspection failed: " + ex.Message); AppendLog(ex.ToString()); }
        }

        private async Task ScanFastboot()
        {
            if (!File.Exists(adbPath.Text)) { SetStatus("Select the platform-tools folder using Browse adb.exe first."); return; }
            string fastboot = Path.Combine(Path.GetDirectoryName(adbPath.Text), "fastboot.exe");
            if (!File.Exists(fastboot)) { SetStatus("fastboot.exe was not found beside adb.exe."); return; }
            try
            {
                SetStatus("Checking Fastboot USB mode...");
                var found = await Task.Run(() => new FastbootDeviceService(fastboot).ListDevices());
                AppendLog("Fastboot devices found: " + found.Count);
                var resetService = new FastbootFactoryResetService(fastboot);
                var availability = new ResetAvailabilityService();
                foreach (var d in found)
                {
                    AppendLog("Fastboot: " + d.Serial + " | " + d.Details);
                    try
                    {
                        var preflight = await Task.Run(() => resetService.Inspect(d.Serial));
                        var assessment = availability.CheckFastboot(preflight);
                        AppendLog("FASTBOOT RESET READINESS: " + assessment.Availability +
                            " | product " + preflight.Product + " | bootloader unlocked: " + preflight.BootloaderUnlocked);
                        AppendLog(assessment.Summary);
                        AppendLog("NEXT STEP: " + assessment.NextStep);
                    }
                    catch (Exception preflightError)
                    {
                        AppendLog("FASTBOOT RESET NOT READY: " + preflightError.Message);
                        AppendLog("No wipe command was sent during readiness inspection.");
                    }
                }
                SetStatus(found.Count == 0 ? "No Fastboot device detected." :
                    "Fastboot inspection complete. Check the log for reset readiness; no wipe was sent.");
            }
            catch (Exception ex) { SetStatus("Fastboot scan failed: " + ex.Message); AppendLog(ex.ToString()); }
        }

        private async Task InstallApkToSelectedDevice()
        {
            if (devices.SelectedIndex < 0 || devices.SelectedIndex >= detected.Count)
            {
                SetStatus("Select one Android device before installing an APK.");
                return;
            }
            if (!File.Exists(adbPath.Text))
            {
                SetStatus("Select a valid adb.exe from official Android platform-tools first.");
                return;
            }

            var selected = detected[devices.SelectedIndex];
            if (!selected.IsAuthorized)
            {
                SetStatus("APK installation requires an already-authorized ADB connection. No package was installed.");
                MessageBox.Show(this,
                    "This phone is not authorized for ADB installation. If you own it, unlock the phone and approve the USB debugging prompt for this computer. A locked phone or MTP-only connection cannot be treated as ADB authorization.",
                    "ADB authorization required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new OpenFileDialog
            {
                Title = "Choose the Android APK to install",
                Filter = "Android application package (*.apk)|*.apk",
                CheckFileExists = true,
                Multiselect = false
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                string target = selected.Serial + " | " + Value(selected.Manufacturer) + " " + Value(selected.Model);
                var answer = MessageBox.Show(this,
                    "Install or update this application on exactly this selected phone?\r\n\r\nTARGET: " + target +
                    "\r\nAPK: " + Path.GetFileName(dialog.FileName) +
                    "\r\n\r\nAndroid will enforce package signing and compatibility checks. This action does not install firmware or bypass device protections.",
                    "Confirm APK installation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (answer != DialogResult.Yes)
                {
                    AppendLog("APK installation cancelled. No package was sent.");
                    return;
                }

                installApkButton.Enabled = false;
                try
                {
                    SetStatus("Rechecking ADB authorization and installing selected APK...");
                    string result = await Task.Run(() => new AndroidAppInstaller(
                        new AdbCommandRunner(adbPath.Text)).InstallOrUpdate(selected.Serial, dialog.FileName));
                    AppendLog("APK INSTALL/UPDATE CONFIRMED BY ADB: " + Path.GetFileName(dialog.FileName) +
                        " | target " + target + " | " + result);
                    SetStatus("ADB reported APK installation success. Check the phone and open the app to verify.");
                    MessageBox.Show(this,
                        "ADB reported that the APK was installed or updated. Confirm the app appears and opens correctly on the selected phone.",
                        "APK installation result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    AppendLog("APK INSTALLATION STOPPED: " + ex.Message);
                    SetStatus("APK installation failed or was not confirmed: " + ex.Message);
                    MessageBox.Show(this, ex.Message + "\r\n\r\nNo successful installation is being reported.",
                        "APK installation stopped", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                finally
                {
                    UpdateSelection();
                }
            }
        }

        private void VerifyFirmwareForSelectedDevice()
        {
            if (devices.SelectedIndex < 0 || devices.SelectedIndex >= detected.Count)
            {
                SetStatus("Select a phone before checking a firmware package.");
                return;
            }
            var selected = detected[devices.SelectedIndex];
            if (string.IsNullOrWhiteSpace(selected.Model))
            {
                SetStatus("Exact device model is missing. Firmware verification is blocked.");
                return;
            }

            using (var fileDialog = new OpenFileDialog
            {
                Title = "Select official firmware package",
                Filter = "Firmware packages (*.*)|*.*",
                CheckFileExists = true,
                Multiselect = false
            })
            {
                if (fileDialog.ShowDialog(this) != DialogResult.OK) return;
                using (var prompt = new Form
                {
                    Text = "Firmware package verification",
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MinimizeBox = false,
                    MaximizeBox = false,
                    ShowInTaskbar = false,
                    ClientSize = new Size(570, 250),
                    BackColor = panelColor,
                    ForeColor = textColor,
                    Font = new Font("Segoe UI", 9F)
                })
                {
                    var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 2, RowCount = 4, BackColor = panelColor };
                    layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
                    layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                    layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
                    layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
                    layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
                    layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

                    var model = new TextBox { Dock = DockStyle.Fill, Text = selected.Model, BackColor = Color.FromArgb(7, 11, 26), ForeColor = textColor };
                    var checksum = new TextBox { Dock = DockStyle.Fill, BackColor = Color.FromArgb(7, 11, 26), ForeColor = textColor };
                    var source = new TextBox { Dock = DockStyle.Fill, BackColor = Color.FromArgb(7, 11, 26), ForeColor = textColor };
                    layout.Controls.Add(new Label { Text = "Firmware target model", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = textColor }, 0, 0);
                    layout.Controls.Add(model, 1, 0);
                    layout.Controls.Add(new Label { Text = "Official SHA-256", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = textColor }, 0, 1);
                    layout.Controls.Add(checksum, 1, 1);
                    layout.Controls.Add(new Label { Text = "Official HTTPS source", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = textColor }, 0, 2);
                    layout.Controls.Add(source, 1, 2);
                    var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, BackColor = panelColor };
                    var verify = new Button { Text = "VERIFY PACKAGE", DialogResult = DialogResult.OK, Width = 145, Height = 34 };
                    var cancel = new Button { Text = "CANCEL", DialogResult = DialogResult.Cancel, Width = 95, Height = 34 };
                    buttons.Controls.Add(verify);
                    buttons.Controls.Add(cancel);
                    layout.Controls.Add(buttons, 0, 3);
                    layout.SetColumnSpan(buttons, 2);
                    prompt.Controls.Add(layout);
                    prompt.AcceptButton = verify;
                    prompt.CancelButton = cancel;

                    if (prompt.ShowDialog(this) != DialogResult.OK) return;
                    try
                    {
                        var result = new FirmwarePackageVerifier().Verify(
                            selected.Model, model.Text, fileDialog.FileName, checksum.Text, source.Text);
                        AppendLog("FIRMWARE PACKAGE PREFLIGHT PASSED: " + Path.GetFileName(result.FilePath) +
                            " | model " + result.Model + " | SHA-256 " + result.Sha256);
                        AppendLog("Firmware source recorded: " + result.SourceUrl);
                        AppendLog(result.Summary);
                        SetStatus("Package checksum and model-text checks passed. Firmware flashing is not implemented.");
                        MessageBox.Show(this,
                            result.Summary + "\r\n\r\nFile: " + Path.GetFileName(result.FilePath) +
                            "\r\nSHA-256: " + result.Sha256 +
                            "\r\n\r\nNo firmware was installed. A trusted checksum does not prove that the package is signed, region-compatible, or safe to flash.",
                            "Firmware package preflight", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        AppendLog("FIRMWARE PACKAGE PREFLIGHT BLOCKED: " + ex.Message);
                        SetStatus("Firmware package check failed: " + ex.Message);
                        MessageBox.Show(this, ex.Message + "\r\nNo firmware was flashed.",
                            "Firmware package rejected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private async Task StartFastbootWipe()
        {
            if (!File.Exists(adbPath.Text))
            {
                SetStatus("Browse to the official Android platform-tools adb.exe first; fastboot.exe must be beside it.");
                return;
            }
            string fastbootPath = Path.Combine(Path.GetDirectoryName(adbPath.Text), "fastboot.exe");
            if (!File.Exists(fastbootPath))
            {
                SetStatus("fastboot.exe was not found beside adb.exe.");
                return;
            }

            fastbootWipeButton.Enabled = false;
            try
            {
                SetStatus("Scanning for exactly one fastboot device...");
                var service = new FastbootFactoryResetService(fastbootPath);
                var found = await Task.Run(() => new FastbootDeviceService(fastbootPath).ListDevices());
                if (found.Count != 1)
                    throw new InvalidOperationException("Exactly one fastboot device must be connected. Found: " + found.Count + ". No wipe command was sent.");

                var target = found[0];
                var preflight = await Task.Run(() => service.Inspect(target.Serial));
                AppendLog("FASTBOOT PREFLIGHT: serial " + target.Serial + " | product " + preflight.Product + " | bootloader already unlocked.");
                using (var confirm = new FastbootWipeDialog(preflight.Serial, preflight.Product))
                {
                    if (confirm.ShowDialog(this) != DialogResult.OK)
                    {
                        AppendLog("Fastboot wipe cancelled. No wipe command was sent.");
                        SetStatus("Fastboot wipe cancelled.");
                        return;
                    }
                    var result = await Task.Run(() => service.Wipe(preflight, preflight.Serial, preflight.Product,
                        confirm.OwnerConfirmed, confirm.DataLossAccepted, confirm.ConfirmationPhrase));
                    AppendLog("FASTBOOT WIPE COMMAND ACCEPTED: " + result.Message);
                    AppendLog("FASTBOOT REBOOT REQUEST: " + (result.RebootCommandAccepted ? "ACCEPTED" : "NOT ACCEPTED — inspect the phone before doing anything else."));
                    SetStatus(result.RebootCommandAccepted
                        ? "Wipe command and reboot request accepted. Verify startup and owner account setup; erasure is not independently proven."
                        : "Wipe command accepted, but automatic reboot failed. Inspect the phone; do not repeat the wipe blindly.");
                    MessageBox.Show(this, result.Message + "\r\n\r\nDo not report a fully verified factory reset until the phone has restarted and the owner confirms setup completed.", "Fastboot wipe result", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                AppendLog("FASTBOOT WIPE STOPPED SAFELY: " + ex.Message);
                SetStatus("Fastboot wipe stopped: " + ex.Message);
                MessageBox.Show(this, ex.Message + "\r\nNo wipe success is being reported.", "Fastboot reset stopped", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { fastbootWipeButton.Enabled = true; }
        }

        private async Task IdentifySelected()
        {
            if (devices.SelectedIndex < 0 || devices.SelectedIndex >= detected.Count) return;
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
                AppendLog("DEVICE IDENTITY: " + Value(full.Manufacturer) + " " + Value(full.Model));
                AppendLog("Product: " + Value(full.Product) + " | Android: " + Value(full.AndroidVersion) + " | API level: " + Value(full.SdkVersion));
                AppendLog("Security patch: " + Value(full.SecurityPatch));
                AppendLog("Build fingerprint: " + Value(full.BuildFingerprint));
                AppendLog("Identity source: Android read-only system properties via authorized ADB.");
                AppendLog("Reset capability: NOT inferred from brand or diagnostics; exact-model validation is still required.");
                SetStatus("Device diagnostics collected. Confirm the physical model before any service action.");
            }
            catch (Exception ex) { SetStatus("Identification failed: " + ex.Message); AppendLog(ex.ToString()); }
            finally { UpdateSelection(); }
        }

        private void CheckResetAvailability()
        {
            if (devices.SelectedIndex < 0 || devices.SelectedIndex >= detected.Count)
            {
                SetStatus("Select a detected device before checking reset availability.");
                return;
            }

            var device = detected[devices.SelectedIndex];
            var assessment = new ResetAvailabilityService().Check(device);
            string report = "DEVICE: " + assessment.Manufacturer + " " + assessment.Model +
                "\r\nCONNECTION: " + assessment.ConnectionState +
                "\r\n\r\nAVAILABILITY: " + assessment.Availability.ToString().ToUpperInvariant() +
                "\r\n\r\n" + assessment.Summary +
                "\r\n\r\nNEXT STEP: " + assessment.NextStep +
                "\r\n\r\nLAPTOP PERFORMS WIPE: NO";
            AppendLog("RESET AVAILABILITY: " + assessment.Availability + " | " +
                assessment.Manufacturer + " " + assessment.Model + " | Laptop wipe: no.");
            AppendLog(assessment.Summary);
            SetStatus("Reset availability checked: " + assessment.Availability + ".");
            MessageBox.Show(this, report, "LENZ-MOBILE — Factory Reset Availability", MessageBoxButtons.OK,
                assessment.Availability == FactoryResetAvailability.OwnerMustCompleteOnPhone
                    ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void RunSafetyChecks()
        {
            if (devices.SelectedIndex < 0 || devices.SelectedIndex >= detected.Count)
            {
                SetStatus("No ADB device selected. Inspect Windows USB to collect a hardware fingerprint.");
                AppendLog("Safety check blocked: no selected ADB device.");
                return;
            }
            var d = detected[devices.SelectedIndex];
            bool authorized = d.IsAuthorized;
            bool modelKnown = !String.IsNullOrWhiteSpace(d.Model);
            AppendLog("SAFETY CHECK — " + d.Serial);
            AppendLog("ADB authorization: " + (authorized ? "PASS" : "NOT AUTHORIZED"));
            AppendLog("Model reported by ADB: " + (modelKnown ? d.Model : "NOT AVAILABLE"));
            AppendLog("Ownership, physical model, backup and data-loss acceptance require owner confirmation.");
            AppendLog("Exact-model reset adapter: NOT VALIDATED — wipe remains disabled.");
            SetStatus(authorized && modelKnown ? "Partial preflight passed. No verified reset adapter is available." : "Preflight incomplete. Check authorization and model identification.");
        }

        private async Task StartGuidedReset()
        {
            if (devices.SelectedIndex < 0 || devices.SelectedIndex >= detected.Count || !File.Exists(adbPath.Text))
            {
                SetStatus("Select an already-authorized ADB device and a valid adb.exe first.");
                return;
            }

            var selected = detected[devices.SelectedIndex];
            if (!selected.IsAuthorized)
            {
                var lockedGuide = new FactoryResetGuide();
                MessageBox.Show(this, lockedGuide.GetLockedDeviceInstructions(selected),
                    "Forgot password — supported reset route", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AppendLog("Forgot-password guidance shown for " + selected.Manufacturer + " " + selected.Model +
                    ". ADB was not authorized; no reset command was sent.");
                SetStatus("Phone is not ADB-authorized. Laptop reset is unavailable without a verified model-specific service route.");
                return;
            }

            resetButton.Enabled = false;
            try
            {
                SetStatus("Rechecking selected phone identity...");
                var service = new AndroidDeviceService(new AdbCommandRunner(adbPath.Text));
                var current = await Task.Run(() => service.InspectAuthorizedDevice(selected.Serial));
                if (!string.Equals(current.Serial, selected.Serial, StringComparison.Ordinal))
                    throw new InvalidOperationException("The connected device changed during the identity check. No action was taken.");

                using (var confirmation = new GuidedResetDialog(current.Manufacturer, current.Model, current.Serial))
                {
                    if (confirmation.ShowDialog(this) != DialogResult.OK)
                    {
                        AppendLog("Guided reset cancelled by owner. No device command was sent.");
                        SetStatus("Reset cancelled. No data was erased.");
                        return;
                    }
                }

                // Recheck authorization immediately before requesting recovery.
                await Task.Run(() => service.RebootToRecovery(current.Serial));
                AppendLog("Owner checks completed. Standard Android recovery reboot requested for " + current.Manufacturer + " " + current.Model + ".");
                AppendLog("No wipe command was sent by LENZ-MOBILE. Owner must confirm the wipe in official recovery.");
                var guide = new FactoryResetGuide();
                MessageBox.Show(this, guide.GetRecoveryInstructions(current), "Continue on the phone — final wipe is owner-confirmed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                var completion = MessageBox.Show(this,
                    "Have you personally completed 'Wipe data/factory reset' in the phone's official recovery menu and selected 'Reboot system now'?\r\n\r\nChoose No if the wipe is still pending. LENZ-MOBILE cannot independently prove that recovery erased the data.",
                    "Owner completion check", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (completion == DialogResult.Yes)
                {
                    AppendLog("OWNER-REPORTED: owner states the recovery wipe was completed and the phone was told to reboot. This is not independent technical verification.");
                    SetStatus("Owner reported wipe completion. Reconnect after startup; LENZ-MOBILE has not independently verified erasure.");
                }
                else
                {
                    AppendLog("RESET PENDING: owner has not confirmed completion of the on-device recovery wipe.");
                    SetStatus("Reset remains pending on the phone. No successful reset is being reported.");
                }
            }
            catch (Exception ex)
            {
                SetStatus("Guided reset could not continue: " + ex.Message);
                AppendLog("Guided reset stopped safely: " + ex.Message);
                MessageBox.Show(this, ex.Message + "\r\n\r\nNo successful reset is being reported.", "Reset workflow stopped", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                UpdateSelection();
            }
        }

        private async Task RequestRecovery()
        {
            if (devices.SelectedIndex < 0 || devices.SelectedIndex >= detected.Count) return;
            var d = detected[devices.SelectedIndex];
            if (!d.IsAuthorized) return;
            var answer = MessageBox.Show(this, "Request standard recovery reboot for this already-authorized device? This does NOT erase data. Continue only with owner permission.", "Confirm recovery reboot", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;
            recoveryButton.Enabled = false;
            try
            {
                await Task.Run(() => new AndroidDeviceService(new AdbCommandRunner(adbPath.Text)).RebootToRecovery(d.Serial));
                AppendLog("Recovery reboot requested. No wipe command was sent.");
                SetStatus("Recovery reboot request sent. The owner must operate the official recovery menu.");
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
            resetButton.Enabled = selected && File.Exists(adbPath.Text);
            availabilityButton.Enabled = selected;
            if (selected)
            {
                var d = detected[devices.SelectedIndex];
                deviceBrand.Text = "Brand       :  " + (String.IsNullOrWhiteSpace(d.Manufacturer) ? "Not reported" : d.Manufacturer);
                deviceModel.Text = "Model       :  " + (String.IsNullOrWhiteSpace(d.Model) ? "Not reported" : d.Model);
                deviceMode.Text = "USB Mode :  ADB";
                deviceState.Text = "Status       :  " + d.State;
            }
            else
            {
                deviceBrand.Text = "Brand       :  Not identified";
                deviceModel.Text = "Model       :  Not identified";
                deviceMode.Text = "USB Mode :  Waiting for scan";
                deviceState.Text = "Status       :  Not checked";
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
                catch (Exception ex) { SetStatus("Report export failed: " + ex.Message); AppendLog(ex.ToString()); }
            }
        }

        private void ShowBrandCoverage()
        {
            AppendLog("=== BRAND COVERAGE / RESEARCH TARGETS ===");
            foreach (var item in DeviceSupportCatalog.GetCoverageRoadmap())
                AppendLog(item.Brand + " | " + item.DeviceCategory + " | " + item.DetectionState);
            SetStatus("Brand coverage written to the activity log. Exact-model support requires separate validation.");
        }

        private void ShowSettings()
        {
            MessageBox.Show(this,
                "LENZ-MOBILE settings\r\n\r\nADB executable: " + (String.IsNullOrWhiteSpace(adbPath.Text) ? "Not selected" : adbPath.Text) +
                "\r\n\r\nThis build uses local Windows USB inventory and official Android platform-tools. It does not bypass device locks or anti-theft protection.",
                "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string Value(string value)
        {
            return String.IsNullOrWhiteSpace(value) ? "Not reported" : value.Trim();
        }

        private void SetStatus(string message) { status.Text = "●  " + message; }
        private void AppendLog(string message) { log.AppendText("[" + DateTime.Now.ToString("HH:mm:ss") + "]  " + message + Environment.NewLine); }
    }
}
