package com.lenzmobile.android

import android.app.Activity
import android.app.AlertDialog
import android.app.PendingIntent
import android.content.BroadcastReceiver
import android.content.Context
import android.content.Intent
import android.content.IntentFilter
import android.net.Uri
import android.provider.Settings
import android.hardware.usb.UsbDevice
import android.hardware.usb.UsbManager
import android.os.Bundle
import android.os.Build
import android.view.Gravity
import android.view.View
import android.widget.Button
import android.widget.LinearLayout
import android.widget.ScrollView
import android.widget.TextView

class MainActivity : Activity() {
    private lateinit var usbManager: UsbManager
    private lateinit var output: TextView
    private lateinit var status: TextView
    private val permissionAction = "com.lenzmobile.android.USB_PERMISSION"
    private val installRequestCode = 4102

    private val usbReceiver = object : BroadcastReceiver() {
        override fun onReceive(context: Context, intent: Intent) {
            when (intent.action) {
                permissionAction -> {
                    val device = intent.getParcelableExtra<UsbDevice>(UsbManager.EXTRA_DEVICE)
                    val granted = intent.getBooleanExtra(UsbManager.EXTRA_PERMISSION_GRANTED, false)
                    status.text = if (granted) "USB permission granted for this session." else "USB permission not granted."
                    showDevices(device)
                }
                UsbManager.ACTION_USB_DEVICE_ATTACHED,
                UsbManager.ACTION_USB_DEVICE_DETACHED -> showDevices(null)
            }
        }
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        usbManager = getSystemService(Context.USB_SERVICE) as UsbManager

        val root = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(28, 34, 28, 24)
            setBackgroundColor(0xFF10121B.toInt())
        }
        val heading = TextView(this).apply {
            text = "LENZ-MOBILE"
            textSize = 27f
            setTextColor(0xFFFFFFFF.toInt())
        }
        val subtitle = TextView(this).apply {
            text = "ANDROID USB SERVICE COMPANION"
            textSize = 12f
            setTextColor(0xFF9B9EB5.toInt())
            setPadding(0, 4, 0, 18)
        }
        status = TextView(this).apply {
            text = "Connect another phone using a USB-OTG adapter, then scan."
            textSize = 14f
            setTextColor(0xFF71D9D0.toInt())
            setPadding(0, 8, 0, 16)
        }
        val installOwnPhone = Button(this).apply {
            text = "INSTALL APK ON THIS PHONE"
            setOnClickListener { startApkInstallFlow() }
        }
        val scan = Button(this).apply {
            text = "SCAN USB DEVICES"
            setOnClickListener { showDevices(null) }
        }
        val forgottenHelp = Button(this).apply {
            text = "FORGOTTEN SCREEN LOCK? START RESET CHECK"
            setOnClickListener { showForgottenHelp() }
        }
        val shareReport = Button(this).apply {
            text = "SHARE DEVICE REPORT"
            setOnClickListener { shareDeviceReport() }
        }
        val warning = TextView(this).apply {
            text = "Connect and identify the phone first. Reset options depend on its exact model and supported servicing method."
            textSize = 13f
            setTextColor(0xFFFFD18A.toInt())
            setPadding(0, 18, 0, 18)
        }
        output = TextView(this).apply {
            text = "No scan performed yet."
            textSize = 14f
            setTextColor(0xFFE5E7F2.toInt())
            setPadding(0, 10, 0, 10)
        }
        val scroll = ScrollView(this).apply { addView(output) }
        root.addView(heading)
        root.addView(subtitle)
        root.addView(status)
        root.addView(installOwnPhone)
        root.addView(scan)
        root.addView(forgottenHelp)
        root.addView(shareReport)
        root.addView(warning)
        root.addView(scroll, LinearLayout.LayoutParams(-1, 0, 1f))
        setContentView(root)

        val filter = IntentFilter().apply {
            addAction(permissionAction)
            addAction(UsbManager.ACTION_USB_DEVICE_ATTACHED)
            addAction(UsbManager.ACTION_USB_DEVICE_DETACHED)
        }
        if (Build.VERSION.SDK_INT >= 33) {
            registerReceiver(usbReceiver, filter, RECEIVER_NOT_EXPORTED)
        } else {
            @Suppress("DEPRECATION")
            registerReceiver(usbReceiver, filter)
        }
        showDevices(null)
    }

    override fun onDestroy() {
        try { unregisterReceiver(usbReceiver) } catch (_: IllegalArgumentException) { }
        super.onDestroy()
    }

    private fun startApkInstallFlow() {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O && !packageManager.canRequestPackageInstalls()) {
            AlertDialog.Builder(this)
                .setTitle("Allow APK installation")
                .setMessage("Android requires your approval before LENZ-MOBILE can open an APK for installation. This permission does not disable Play Protect or Android package checks.")
                .setNegativeButton("CANCEL", null)
                .setPositiveButton("OPEN SETTINGS") { _, _ ->
                    startActivity(Intent(Settings.ACTION_MANAGE_UNKNOWN_APP_SOURCES, Uri.parse("package:$packageName")))
                }
                .show()
            return
        }
        val picker = Intent(Intent.ACTION_OPEN_DOCUMENT).apply {
            addCategory(Intent.CATEGORY_OPENABLE)
            type = "application/vnd.android.package-archive"
        }
        try {
            startActivityForResult(picker, installRequestCode)
        } catch (_: Exception) {
            status.text = "No compatible file picker is available."
        }
    }

    @Deprecated("Uses the platform activity-result callback for broad Android compatibility")
    override fun onActivityResult(requestCode: Int, resultCode: Int, data: Intent?) {
        super.onActivityResult(requestCode, resultCode, data)
        if (requestCode != installRequestCode || resultCode != RESULT_OK) return
        val apkUri = data?.data ?: return
        val installIntent = Intent(Intent.ACTION_INSTALL_PACKAGE).apply {
            this.data = apkUri
            addFlags(Intent.FLAG_GRANT_READ_URI_PERMISSION)
            putExtra(Intent.EXTRA_RETURN_RESULT, true)
        }
        try {
            startActivity(installIntent)
            status.text = "Android package installer opened. Review the app details and approve or cancel installation."
        } catch (error: Exception) {
            status.text = "Could not open Android's package installer: ${error.message ?: "unknown error"}"
        }
    }

    private fun shareDeviceReport() {
        val report = output.text?.toString()?.trim().orEmpty()
        if (report.isEmpty() || report == "No scan performed yet.") {
            status.text = "Scan a connected phone before sharing its device report."
            return
        }
        val shareIntent = Intent(Intent.ACTION_SEND).apply {
            type = "text/plain"
            putExtra(Intent.EXTRA_SUBJECT, "LENZ-MOBILE USB device fingerprint")
            putExtra(Intent.EXTRA_TEXT, "LENZ-MOBILE DEVICE REPORT\n\n$report\n\nNote: USB identification is not proof of reset support.")
        }
        startActivity(Intent.createChooser(shareIntent, "Share device report"))
    }

    private fun showForgottenHelp() {
        val message = "LENZ-MOBILE FACTORY RESET WORKFLOW\n\n1. Connect the phone by USB-OTG and identify its exact model.\n2. Check whether a supported reset procedure exists for that model and connection mode.\n3. Confirm owner authorization and acceptance of permanent data loss.\n4. Run only a verified reset procedure and check the result.\n\nA supported factory reset can erase local data and remove the existing screen lock. It cannot recover data. Some Android phones require the Google account previously synced to the phone after reset. If those details are forgotten, account recovery may be needed.\n\nIMPORTANT: This Android build currently identifies USB devices only; it does not yet execute phone resets. No reset will be started by this screen."
        AlertDialog.Builder(this)
            .setTitle("Factory reset service")
            .setMessage(message)
            .setNeutralButton("RECOVER GOOGLE ACCOUNT") { _, _ -> openHelpPage("https://accounts.google.com/signin/recovery") }
            .setNegativeButton("FIND FORGOTTEN EMAIL") { _, _ -> openHelpPage("https://accounts.google.com/signin/usernamerecovery") }
            .setPositiveButton("START DEVICE CHECK") { _, _ -> showDevices(null) }
            .show()
    }

    private fun openHelpPage(url: String) {
        try { startActivity(Intent(Intent.ACTION_VIEW, android.net.Uri.parse(url))) }
        catch (_: Exception) { status.text = "Open Google Account Recovery in your browser." }
    }

    private fun showDevices(permissionDevice: UsbDevice?) {
        val devices = usbManager.deviceList.values.sortedBy { it.deviceName }
        if (devices.isEmpty()) {
            output.text = "NO USB DEVICE DETECTED\n\n1. Connect a USB-OTG adapter to this phone.\n2. Connect the customer phone with a data-capable USB cable.\n3. Unlock this A12 and approve the USB permission prompt if shown.\n4. Tap SCAN USB DEVICES.\n\nSome cables are charge-only and will not transfer data."
            return
        }

        val report = StringBuilder("USB DEVICES FOUND: ${devices.size}\n")
        devices.forEachIndexed { index, device ->
            val permitted = usbManager.hasPermission(device)
            val identity = if (permitted) UsbDeviceIdentity.inspect(device) else null
            val manufacturer = if (permitted) device.manufacturerName?.takeIf { it.isNotBlank() } ?: "Not supplied" else "USB permission required"
            val product = if (permitted) device.productName?.takeIf { it.isNotBlank() } ?: "Not supplied" else "USB permission required"
            report.append("\n--------------------------------\n")
            report.append("DEVICE ${index + 1}\n")
            report.append("USB device path: ${device.deviceName}\n")
            report.append("Manufacturer descriptor: ${manufacturer}\n")
            report.append("Product descriptor: ${product}\n")
            report.append("Retail model hint: ${identity?.retailModelHint ?: "Not available until permission is granted"} (descriptor only; not verified)\n")
            report.append("Vendor ID: ${device.vendorId} (0x${device.vendorId.toString(16).padStart(4, '0')})\n")
            report.append("Product ID: ${device.productId} (0x${device.productId.toString(16).padStart(4, '0')})\n")
            report.append("Family hint: ${identity?.familyHint ?: "Not assessed until permission is granted"} (not exact model verification)\n")
            identity?.chipsetHint?.let { report.append("Chipset hint: ${it}\n") }
            report.append("${identity?.descriptorSummary ?: "USB descriptor strings not read; permission required."}\n")
            report.append("Interfaces: ${device.interfaceCount}\n")
            report.append("${identity?.interfaceSummary ?: "Interface details not inspected."}\n")
            report.append("Permission: ${if (permitted) "Granted" else "Not granted"}\n")
            report.append("Reset availability: NOT AVAILABLE — this Android companion has no reset adapter. USB permission does not authorize a reset.\n")
            if (!permitted && permissionDevice == null) {
                report.append("Requesting USB access...\n")
                requestUsbPermission(device)
            }
        }
        output.text = report.toString()
    }

    private fun requestUsbPermission(device: UsbDevice) {
        val intent = PendingIntent.getBroadcast(
            this, device.deviceId, Intent(permissionAction).setPackage(packageName),
            PendingIntent.FLAG_UPDATE_CURRENT or PendingIntent.FLAG_IMMUTABLE
        )
        usbManager.requestPermission(device, intent)
    }


}
