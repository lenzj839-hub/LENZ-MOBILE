using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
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
        private readonly Button scanButton = new Button();
        private readonly Button recoveryButton = new Button();
        private IList<AndroidDevice> detected = new List<AndroidDevice>();
        private IList<UsbInterface> lastUsbInventory = new List<UsbInterface>();
        private readonly Button exportReportButton = new Button();

        public MainForm()
        {
            Text = "LENZ-MOBILE | USB Factory Reset Assistant";
            MinimumSize = new Size(760, 560);
            Size = new Size(900, 680);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(19, 22, 31);
            ForeColor = Color.White;
            BuildLayout();
            SetStatus("Connect an Android phone with a USB data cable. Select the official adb.exe, then scan.");
        }

        private void BuildLayout()
        {
            var heading = new Label { Text = "LENZ-MOBILE", Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(24, 18) };
            var subtitle = new Label { Text = "Laptop-controlled USB device detection and factory-reset preparation", Font = new Font("Segoe UI", 9), ForeColor = Color.LightGray, AutoSize = true, Location = new Point(27, 58) };
            Controls.Add(heading); Controls.Add(subtitle);

            var adbLabel = new Label { Text = "Android platform-tools (adb.exe)", AutoSize = true, Location = new Point(28, 105) };
            adbPath.SetBounds(28, 128, 650, 28);
            adbPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            var browse = MakeButton("Browse", 690, 126, 150, 32);
            browse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            browse.Click += BrowseAdb;
            scanButton.Text = "Scan USB devices";
            scanButton.SetBounds(28, 172, 180, 38);
            scanButton.Click += async (s, e) => await ScanDevices();
            var usbButton = MakeButton("Inspect Windows USB", 220, 172, 190, 38);
            usbButton.Click += async (s, e) => await InspectUsbHardware();
            var fastbootButton = MakeButton("Scan Fastboot", 425, 172, 170, 38);
            fastbootButton.Click += async (s, e) => await ScanFastboot();
            Controls.Add(adbLabel); Controls.Add(adbPath); Controls.Add(browse); Controls.Add(scanButton); Controls.Add(usbButton); Controls.Add(fastbootButton);
            var coverageButton = MakeButton("Brand coverage", 610, 172, 190, 38);
            coverageButton.Click += (sender, args) => ShowBrandCoverage();
            Controls.Add(coverageButton);
            exportReportButton.Text = "Export USB fingerprint report";
            exportReportButton.SetBounds(610, 215, 230, 32);
            exportReportButton.Enabled = false;
            exportReportButton.Click += (sender, args) => ExportUsbReport();
            Controls.Add(exportReportButton);

            var deviceLabel = new Label { Text = "Detected Android devices", AutoSize = true, Location = new Point(28, 230) };
            devices.SetBounds(28, 254, 380, 230);
            devices.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            devices.BackColor = Color.FromArgb(30, 34, 46);
            devices.ForeColor = Color.White;
            devices.SelectedIndexChanged += (s, e) => UpdateSelection();
            Controls.Add(deviceLabel); Controls.Add(devices);

            recoveryButton.Text = "Request recovery reboot";
            recoveryButton.SetBounds(430, 254, 220, 38);
            recoveryButton.Enabled = false;
            recoveryButton.Click += async (s, e) => await RequestRecovery();
            recoveryButton.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Controls.Add(recoveryButton);

            var limitation = new Label
            {
                Text = "LOCKED-PHONE NOTE\r\nThis first desktop build can detect ADB states and request recovery reboot only when ADB is already authorized. It cannot yet reset a fully locked phone with no authorized USB interface. No data is erased by this button.",
                Location = new Point(430, 305), Size = new Size(410, 130), ForeColor = Color.Khaki,
                Font = new Font("Segoe UI", 9), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            Controls.Add(limitation);

            status.SetBounds(28, 500, 810, 36);
            status.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            status.ForeColor = Color.LightSkyBlue;
            Controls.Add(status);

            log.Multiline = true; log.ReadOnly = true; log.ScrollBars = ScrollBars.Vertical;
            log.SetBounds(28, 540, 812, 82);
            log.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            log.BackColor = Color.FromArgb(30, 34, 46); log.ForeColor = Color.White;
            Controls.Add(log);
        }

        private static Button MakeButton(string text, int x, int y, int width, int height)
        {
            return new Button { Text = text, Location = new Point(x, y), Size = new Size(width, height) };
        }

        private void BrowseAdb(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog { Title = "Select official Android platform-tools adb.exe", Filter = "ADB executable (adb.exe)|adb.exe|Executable files (*.exe)|*.exe" })
            {
                if (dialog.ShowDialog(this) == DialogResult.OK) adbPath.Text = dialog.FileName;
            }
        }

        private async Task ScanDevices()
        {
            if (!File.Exists(adbPath.Text))
            {
                SetStatus("Select a valid adb.exe first.");
                return;
            }

            scanButton.Enabled = false;
            recoveryButton.Enabled = false;
            SetStatus("Scanning USB-connected Android devices...");
            try
            {
                var service = new AndroidDeviceService(new AdbCommandRunner(adbPath.Text));
                detected = await Task.Run(() => service.ListDevices());
                devices.Items.Clear();
                foreach (var device in detected)
                    devices.Items.Add(device.Serial + " | " + device.State + " | " + (string.IsNullOrWhiteSpace(device.Model) ? "Model not available" : device.Model));

                AppendLog("Scan complete. Devices found: " + detected.Count);
                if (detected.Count == 0)
                    SetStatus("No ADB device detected. Check the USB data cable, Windows driver, and whether the phone exposes ADB in its current mode.");
                else
                    SetStatus("Select a device to inspect its connection state. Unauthorized/offline devices cannot receive ADB commands.");
                UpdateSelection();
            }
            catch (Exception ex)
            {
                SetStatus("USB scan failed: " + ex.Message);
                AppendLog(ex.ToString());
            }
            finally { scanButton.Enabled = true; }
        }

        private async Task ScanFastboot()
        {
            if (!File.Exists(adbPath.Text))
            {
                SetStatus("Select the platform-tools folder by choosing its adb.exe first.");
                return;
            }

            string fastbootExe = Path.Combine(Path.GetDirectoryName(adbPath.Text), "fastboot.exe");
            if (!File.Exists(fastbootExe))
            {
                SetStatus("fastboot.exe was not found beside adb.exe. Use the official Android platform-tools package.");
                return;
            }

            SetStatus("Checking for phones exposed in Fastboot USB mode...");
            try
            {
                var service = new FastbootDeviceService(fastbootExe);
                var found = await Task.Run(() => service.ListDevices());
                AppendLog("Fastboot devices found: " + found.Count);
                foreach (var device in found)
                    AppendLog("Fastboot: " + device.Serial + (string.IsNullOrWhiteSpace(device.Details) ? "" : " | " + device.Details));
                SetStatus(found.Count == 0
                    ? "No Fastboot device detected. The phone may use another recovery interface or require a Windows driver."
                    : "Fastboot device detected. This build only identifies it; it does not unlock or erase the phone.");
            }
            catch (Exception ex)
            {
                SetStatus("Fastboot scan failed: " + ex.Message);
                AppendLog(ex.ToString());
            }
        }

        private async Task InspectUsbHardware()
        {
            SetStatus("Reading Windows USB Plug-and-Play inventory...");
            try
            {
                var scanner = new UsbDeviceScanner();
                var usbDevices = await Task.Run(() => scanner.ListUsbInterfaces());
                lastUsbInventory = usbDevices;
                exportReportButton.Enabled = usbDevices.Count > 0;
                AppendLog("Windows reports " + usbDevices.Count + " USB Plug-and-Play interface(s).");
                foreach (var item in usbDevices)
                {
                    // Log the interface description and status. Device IDs can contain long hardware identifiers.
                    AppendLog(item.ToString());
                    var classification = UsbDeviceClassifier.Classify(item.Name, item.DeviceId);
                    AppendLog("LENZ-MOBILE classification: " + classification);
                    if (!string.IsNullOrWhiteSpace(item.DeviceId)) AppendLog("Hardware ID: " + item.DeviceId);
                }
                SetStatus("USB inventory complete. This is hardware detection only; it does not prove a phone supports reset.");
            }
            catch (Exception ex)
            {
                SetStatus("USB inventory failed: " + ex.Message);
                AppendLog(ex.ToString());
            }
        }

        private void UpdateSelection()
        {
            recoveryButton.Enabled = devices.SelectedIndex >= 0 &&
                detected[devices.SelectedIndex].IsAuthorized;
        }

        private async Task RequestRecovery()
        {
            if (devices.SelectedIndex < 0) return;
            var device = detected[devices.SelectedIndex];
            var answer = MessageBox.Show(this,
                "Request this authorized device to reboot into its standard recovery environment?\r\n\r\nThis does NOT erase data. Continue only for a device you own or are authorized to service.",
                "Confirm recovery reboot", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes) return;

            recoveryButton.Enabled = false;
            try
            {
                var service = new AndroidDeviceService(new AdbCommandRunner(adbPath.Text));
                await Task.Run(() => service.RebootToRecovery(device.Serial));
                AppendLog("Recovery reboot requested for " + device.Serial + ". No wipe command was sent.");
                SetStatus("Recovery reboot request sent. This build does not perform the factory wipe.");
            }
            catch (Exception ex)
            {
                SetStatus("Recovery request failed: " + ex.Message);
                AppendLog(ex.ToString());
            }
            finally { UpdateSelection(); }
        }

        private void ExportUsbReport()
        {
            if (lastUsbInventory == null || lastUsbInventory.Count == 0)
            {
                SetStatus("Inspect Windows USB first so there is data to export.");
                return;
            }

            using (var dialog = new SaveFileDialog
            {
                Title = "Save LENZ-MOBILE USB fingerprint report",
                Filter = "JSON report (*.json)|*.json",
                FileName = "lenz-mobile-usb-report.json"
            })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    UsbFingerprintReport.SaveJson(dialog.FileName, lastUsbInventory);
                    AppendLog("USB fingerprint report saved: " + dialog.FileName);
                    SetStatus("Report saved. Review it before sharing because device names may contain identifying text.");
                }
                catch (Exception ex)
                {
                    SetStatus("Report export failed: " + ex.Message);
                    AppendLog(ex.ToString());
                }
            }
        }

        private void ShowBrandCoverage()
        {
            AppendLog("=== DEVICE BRAND COVERAGE ROADMAP ===");
            foreach (var item in DeviceSupportCatalog.GetCoverageRoadmap())
                AppendLog(item.Brand + " | " + item.DeviceCategory + " | " + item.DetectionState);
            SetStatus("Brand roadmap displayed. Exact-model identification and protocol validation are the next stages.");
        }

        private void SetStatus(string message) { status.Text = message; }
        private void AppendLog(string message) { log.AppendText(DateTime.Now.ToString("HH:mm:ss") + "  " + message + Environment.NewLine); }
    }
}
