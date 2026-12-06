package com.lenzmobile.android

import android.hardware.usb.UsbConstants
import android.hardware.usb.UsbDevice

/**
 * Conservative, read-only interpretation of Android USB descriptors.
 *
 * USB descriptor strings and VID/PID values are hints, not cryptographic
 * identity and never sufficient to enable a destructive service operation.
 */
internal data class UsbIdentityAssessment(
    val familyHint: String,
    val retailModelHint: String?,
    val chipsetHint: String?,
    val descriptorSummary: String,
    val interfaceSummary: String
)

internal object UsbDeviceIdentity {
    fun inspect(device: UsbDevice): UsbIdentityAssessment {
        val manufacturer = device.manufacturerName?.trim().orEmpty()
        val product = device.productName?.trim().orEmpty()
        val text = "$manufacturer $product".lowercase()

        val family = when {
            text.contains("samsung") || device.vendorId == 0x04E8 -> "Samsung-family hint"
            text.contains("tecno") -> "TECNO name hint"
            text.contains("itel") -> "itel name hint"
            text.contains("infinix") -> "Infinix name hint"
            text.contains("unisoc") || text.contains("spreadtrum") || device.vendorId == 0x1782 ->
                "Unisoc / Spreadtrum family hint"
            text.contains("mediatek") || device.vendorId == 0x0E8D -> "MediaTek-family hint"
            text.contains("qualcomm") || device.vendorId == 0x05C6 -> "Qualcomm-family hint"
            text.contains("xiaomi") || text.contains("redmi") || device.vendorId == 0x2717 ->
                "Xiaomi / Redmi-family hint"
            text.contains("oppo") || device.vendorId == 0x22D9 -> "OPPO-family hint"
            text.contains("vivo") -> "vivo name hint"
            text.contains("huawei") || device.vendorId == 0x12D1 -> "Huawei-family hint"
            text.contains("google") || device.vendorId == 0x18D1 -> "Google / Android-family hint"
            text.contains("motorola") -> "Motorola name hint"
            text.contains("nokia") || text.contains("hmd") -> "Nokia / HMD name hint"
            text.contains("bontel") -> "Bontel name hint"
            text.contains("apple") || device.vendorId == 0x05AC -> "Apple USB-family hint"
            else -> "Unknown / generic USB device"
        }

        // Only surface an exact-looking retail model when it is literally present
        // in the device-supplied product descriptor. It remains unverified.
        val itelModel = Regex("""\\bitel\\s+[a-z0-9][a-z0-9._ -]*""", RegexOption.IGNORE_CASE)
            .find(product)?.value?.trim()
        val modelHint = itelModel ?: product.takeIf { it.isNotBlank() }

        val chipset = when {
            manufacturer.contains("unisoc", ignoreCase = true) ||
                manufacturer.contains("spreadtrum", ignoreCase = true) ->
                "Manufacturer descriptor says Unisoc / Spreadtrum; chipset model not established"
            else -> null
        }

        val deviceClass = describeClass(device.deviceClass)
        val descriptor = buildString {
            append("Device class: $deviceClass (0x")
            append(device.deviceClass.toString(16).padStart(2, '0'))
            append(")\\n")
            append("Device subclass/protocol: ")
            append(device.deviceSubclass)
            append("/")
            append(device.deviceProtocol)
            append("\\n")
            append("USB release descriptor: ")
            append(device.version.ifBlank { "not supplied" })
        }

        val interfaces = (0 until device.interfaceCount).joinToString("\\n") { index ->
            val usbInterface = device.getInterface(index)
            buildString {
                append("Interface ")
                append(usbInterface.id)
                append(": ")
                append(describeClass(usbInterface.interfaceClass))
                append(" (class 0x")
                append(usbInterface.interfaceClass.toString(16).padStart(2, '0'))
                append(", subclass ")
                append(usbInterface.interfaceSubclass)
                append(", protocol ")
                append(usbInterface.interfaceProtocol)
                append("), endpoints ")
                append(usbInterface.endpointCount)
                for (endpointIndex in 0 until usbInterface.endpointCount) {
                    val endpoint = usbInterface.getEndpoint(endpointIndex)
                    append("\\n  - ")
                    append(if (endpoint.direction == UsbConstants.USB_DIR_IN) "IN" else "OUT")
                    append(" ")
                    append(describeTransfer(endpoint.type))
                    append(", address 0x")
                    append(endpoint.address.toString(16))
                    append(", max packet ")
                    append(endpoint.maxPacketSize)
                }
            }
        }.ifBlank { "No USB interfaces reported." }

        return UsbIdentityAssessment(
            familyHint = family,
            retailModelHint = modelHint,
            chipsetHint = chipset,
            descriptorSummary = descriptor,
            interfaceSummary = interfaces
        )
    }

    private fun describeClass(value: Int): String = when (value) {
        0x00 -> "Defined at interface level"
        0x01 -> "Audio"
        0x02 -> "Communications"
        0x03 -> "Human interface"
        0x06 -> "Still imaging"
        0x08 -> "Mass storage"
        0x0A -> "CDC data"
        0x0E -> "Video"
        0xEF -> "Miscellaneous"
        0xFF -> "Vendor-specific"
        else -> "USB class $value"
    }

    private fun describeTransfer(value: Int): String = when (value) {
        UsbConstants.USB_ENDPOINT_XFER_CONTROL -> "control"
        UsbConstants.USB_ENDPOINT_XFER_ISOC -> "isochronous"
        UsbConstants.USB_ENDPOINT_XFER_BULK -> "bulk"
        UsbConstants.USB_ENDPOINT_XFER_INT -> "interrupt"
        else -> "unknown transfer"
    }
}
