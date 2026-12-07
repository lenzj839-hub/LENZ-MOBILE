using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using LenzMobile.Android;

namespace LenzMobile.Tests
{
    internal static class Program
    {
        private static int passed;
        private static int failed;

        private static int Main()
        {
            Run("Bontel USB hint is detected but never marked reset-capable", TestBontelDetection);
            Run("Samsung brand hint is detected", TestSamsungDetection);
            Run("Google VID alone is not misclassified as ADB", TestGoogleVidNotEnoughForAdb);
            Run("Unisoc family hint is detected without enabling reset", TestUnisocDetection);
            Run("Unverified reset profile is rejected", TestUnverifiedProfileRejected);
            Run("Reset profile requires platform, USB mode and HTTPS documentation", TestIncompleteProfileRejected);
            Run("Ambiguous duplicate exact-model profiles are rejected", TestDuplicateProfilesRejected);
            Run("Unknown model is not assessed as supported", TestUnknownModelBlocked);
            Run("Authorization rejects unverified identity", TestAuthorizationRejectsUnverifiedIdentity);
            Run("Authorization rejects missing owner consent", TestAuthorizationRejectsMissingConsent);
            Run("Authorization rejects wrong confirmation phrase", TestAuthorizationRejectsWrongPhrase);
            Run("Registry requires exact model and USB mode", TestRegistryExactMatch);
            Run("Reset adapter registry rejects HTTP, missing transport, and duplicate adapters", TestUnsafeResetAdaptersRejected);
            Run("Execution refuses missing model adapter without running commands", TestMissingAdapterBlocked);
            Run("Execution calls exact registered adapter and verifies result", TestVerifiedAdapterExecution);
            Run("Execution rejects authorization for a different identity object", TestDifferentIdentityBlocked);
            Run("Recovery guide clearly states no wipe was sent", TestRecoveryGuideDoesNotClaimWipe);
            Run("Forgot-password guide explains unauthorized ADB limits and FRP", TestForgotPasswordGuide);
            Run("Reset availability distinguishes authorized recovery handoff", TestAuthorizedAvailability);
            Run("Reset availability blocks unauthorized laptop reset", TestUnauthorizedAvailability);
            Run("Reset availability requires exact model identification", TestMissingIdentityAvailability);
            Run("Fastboot readiness requires a positively unlocked bootloader", TestFastbootReadiness);
            Run("Fastboot readiness never claims reset completion", TestFastbootReadyDoesNotClaimCompletion);
            Run("Fastboot explicit FAILED output is never treated as success", TestFastbootFailureOutput);
            Run("ADB explicit error output is never treated as success", TestAdbFailureOutput);
            Run("APK installer rejects invalid device serial before any command", TestApkInstallerRejectsInvalidSerial);
            Run("APK installer rejects non-APK files before any command", TestApkInstallerRejectsNonApk);
            Run("Firmware preflight verifies exact model and SHA-256", TestFirmwarePackageVerification);
            Run("Firmware preflight rejects a mismatched model", TestFirmwareModelMismatch);

            Console.WriteLine();
            Console.WriteLine("RESULT: " + passed + " passed; " + failed + " failed.");
            return failed == 0 ? 0 : 1;
        }

        private static void Run(string name, Action test)
        {
            try { test(); passed++; Console.WriteLine("PASS  " + name); }
            catch (Exception ex) { failed++; Console.WriteLine("FAIL  " + name + " :: " + ex.Message); }
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition) throw new Exception(message);
        }

        private static void ExpectInvalid(Action action)
        {
            bool threw = false;
            try { action(); } catch (InvalidOperationException) { threw = true; }
            Assert(threw, "Expected InvalidOperationException.");
        }

        private static DeviceIdentity Identity(string model = "SM-A125F", string mode = "ADB")
        {
            return new DeviceIdentity { Manufacturer = "Samsung", Model = model, Platform = PhonePlatform.Android,
                UsbMode = mode, HardwareId = "USB\\VID_04E8", IsIdentityVerified = true };
        }

        private static ResetExecutionAuthorization Authorization(DeviceIdentity identity)
        {
            return ResetExecutionAuthorization.Create(identity, true, true, true, "ERASE THIS DEVICE");
        }

        private static void TestBontelDetection()
        {
            var result = UsbDeviceClassifier.Classify("Bontel Feature Phone USB Modem", "USB\\VID_1234");
            Assert(result.Family == UsbDeviceFamily.BontelFeaturePhone, "Bontel family was not detected.");
            Assert(!result.IsResetCapable, "A brand hint must never enable reset.");
        }

        private static void TestSamsungDetection()
        {
            var result = UsbDeviceClassifier.Classify("Samsung Android USB Device", "USB\\VID_04E8");
            Assert(result.Family == UsbDeviceFamily.AndroidVendorDevice, "Samsung brand hint was not detected.");
            Assert(!result.IsResetCapable, "Brand detection is not reset proof.");
        }


        private static void TestGoogleVidNotEnoughForAdb()
        {
            var result = UsbDeviceClassifier.Classify("USB Composite Device", "USB\\\\VID_18D1&PID_4EE8");
            Assert(result.Family != UsbDeviceFamily.AndroidAdb, "VID_18D1 alone must not prove an ADB interface.");
            Assert(!result.IsResetCapable, "A VID/PID hint must never enable reset.");
        }

        private static void TestUnisocDetection()
        {
            var result = UsbDeviceClassifier.Classify("Unisoc USB Device", "USB\\\\VID_1234&PID_5678");
            Assert(result.Family == UsbDeviceFamily.UnisocOrSpreadtrum, "Unisoc family hint was not detected.");
            Assert(!result.IsResetCapable, "Chipset-family detection must never enable reset.");
        }

        private static void TestUnverifiedProfileRejected()
        {
            var registry = new DeviceCapabilityProfileRegistry(new[] {
                new DeviceCapabilityProfile { Manufacturer="Samsung", Model="SM-A125F", IsVerified=false,
                    ApprovedResetMethod="test", ManufacturerDocumentation="https://example.com", LaptopOnlyResetSupported=true }
            });
            Assert(registry.FindExact("Samsung", "SM-A125F") == null, "Unverified profile entered the registry.");
        }

        private static DeviceCapabilityProfile ValidCapabilityProfile()
        {
            return new DeviceCapabilityProfile { Manufacturer="Example", Model="MODEL-1",
                Platform=PhonePlatform.Android, RequiredUsbMode="ADB", ApprovedResetMethod="Owner-authorized documented procedure",
                ManufacturerDocumentation="https://manufacturer.example/support/model-1", LaptopOnlyResetSupported=false,
                IsVerified=true };
        }

        private static void TestIncompleteProfileRejected()
        {
            var missingMode = ValidCapabilityProfile();
            missingMode.RequiredUsbMode = "";
            var unknownPlatform = ValidCapabilityProfile();
            unknownPlatform.Platform = PhonePlatform.Unknown;
            var insecureDocs = ValidCapabilityProfile();
            insecureDocs.ManufacturerDocumentation = "http://manufacturer.example/model-1";
            var registry = new DeviceCapabilityProfileRegistry(new[] { missingMode, unknownPlatform, insecureDocs });
            Assert(registry.FindExact("Example", "MODEL-1") == null,
                "Profiles missing required transport/platform or HTTPS documentation must be rejected.");
        }

        private static void TestDuplicateProfilesRejected()
        {
            var first = ValidCapabilityProfile();
            var second = ValidCapabilityProfile();
            second.RequiredUsbMode = "Fastboot";
            var registry = new DeviceCapabilityProfileRegistry(new[] { first, second });
            Assert(registry.FindExact("Example", "MODEL-1") == null,
                "Ambiguous duplicate exact-model profiles must not select an arbitrary procedure.");
        }

        private static void TestUnknownModelBlocked()
        {
            var coordinator = new UniversalResetCoordinator(new DeviceCapabilityProfileRegistry(null));
            var assessment = coordinator.Assess(new ResetRequest { Manufacturer="Bontel", Model="Unknown-Model",
                Platform=PhonePlatform.FeaturePhone, UsbMode="COM", DeviceIsAuthorized=true,
                OwnerAuthorizationConfirmed=true, DataLossAccepted=true });
            Assert(assessment.Status == ResetSupportStatus.NoVerifiedProcedure, "Unknown model was not blocked.");
            Assert(!assessment.CanStartLaptopWorkflow, "Unknown model incorrectly passed preflight.");
        }

        private static void TestAuthorizationRejectsUnverifiedIdentity()
        {
            var identity = Identity(); identity.IsIdentityVerified = false;
            ExpectInvalid(() => ResetExecutionAuthorization.Create(identity, true, true, true, "ERASE THIS DEVICE"));
        }

        private static void TestAuthorizationRejectsMissingConsent()
        {
            ExpectInvalid(() => ResetExecutionAuthorization.Create(Identity(), false, true, true, "ERASE THIS DEVICE"));
        }

        private static void TestAuthorizationRejectsWrongPhrase()
        {
            ExpectInvalid(() => ResetExecutionAuthorization.Create(Identity(), true, true, true, "erase"));
        }

        private static FakeProcedure Procedure(string mode = "ADB")
        {
            return new FakeProcedure { Manufacturer="Samsung", Model="SM-A125F", ProcedureId="TEST-ONLY-NON-DESTRUCTIVE",
                DocumentationUri="https://example.com/test", ValidationRecord="Automated mock adapter; no physical device commands.",
                RequiredUsbMode=mode, SupportsLaptopOnly=true };
        }

        private static void TestRegistryExactMatch()
        {
            var registry = new VerifiedResetProcedureRegistry(new[] { Procedure() });
            Assert(registry.Find(Identity()) != null, "Exact model/mode should match.");
            Assert(registry.Find(Identity("SM-A127F")) == null, "Different model must not match.");
            Assert(registry.Find(Identity("SM-A125F", "MTP")) == null, "Different USB mode must not match.");
        }

        private static void TestUnsafeResetAdaptersRejected()
        {
            var insecureDocs = Procedure();
            insecureDocs.DocumentationUri = "http://example.com/test";
            var missingMode = Procedure();
            missingMode.RequiredUsbMode = " ";
            var duplicateA = Procedure();
            var duplicateB = Procedure();
            duplicateB.ProcedureId = "SECOND-AMBIGUOUS-ADAPTER";

            var registry = new VerifiedResetProcedureRegistry(new[] {
                insecureDocs, missingMode, duplicateA, duplicateB
            });

            Assert(registry.Find(Identity()) == null,
                "HTTP documentation, missing USB mode, or ambiguous duplicate adapters must not be executable.");
        }

        private static void TestMissingAdapterBlocked()
        {
            var procedure = Procedure();
            var service = new ResetExecutionService(new VerifiedResetProcedureRegistry(null));
            ExpectInvalid(() => service.Execute(Identity(), Authorization(Identity())));
            Assert(!procedure.Executed, "No procedure should have executed.");
        }

        private static void TestVerifiedAdapterExecution()
        {
            var identity = Identity();
            var procedure = Procedure();
            var service = new ResetExecutionService(new VerifiedResetProcedureRegistry(new[] { procedure }));
            var result = service.Execute(identity, Authorization(identity));
            Assert(result.Started, "Adapter did not start.");
            Assert(result.Verified, "Adapter verification did not pass.");
            Assert(procedure.Executed && procedure.VerifyCalled, "Adapter execution/verification calls were not recorded.");
        }


        private static void TestRecoveryGuideDoesNotClaimWipe()
        {
            var device = new AndroidDevice { Serial = "TEST-DEVICE", State = "device", Manufacturer = "Samsung",
                Model = "SM-A125F", AndroidVersion = "12", SdkVersion = "31" };
            string guide = new FactoryResetGuide().GetRecoveryInstructions(device);
            Assert(guide.Contains("It did NOT erase data"), "Guide must explicitly state that no data was erased by the app.");
            Assert(guide.Contains("owner performs and confirms"), "Guide must require owner confirmation on the phone.");
            bool rejected = false;
            try { new FactoryResetGuide().GetRecoveryInstructions(new AndroidDevice { State = "unauthorized" }); }
            catch (InvalidOperationException) { rejected = true; }
            Assert(rejected, "Guide must reject an unauthorized device.");
        }

        private static void TestForgotPasswordGuide()
        {
            var device = new AndroidDevice { Serial = "LOCKED-DEVICE", State = "unauthorized",
                Manufacturer = "Samsung", Model = "SM-A125F" };
            string guide = new FactoryResetGuide().GetLockedDeviceInstructions(device);
            Assert(guide.Contains("ADB commands when USB debugging was not enabled"), "Guide must explain why a locked phone blocks ADB.");
            Assert(guide.Contains("does not unlock the phone"), "Guide must not imply a lock bypass.");
            Assert(guide.Contains("Google account previously synced"), "Guide must warn about the previously synced Google account.");
            Assert(guide.Contains("No reset command was sent"), "Guidance must not claim a wipe happened.");
        }

        private static void TestAuthorizedAvailability()
        {
            var result = new ResetAvailabilityService().Check(new AndroidDevice {
                Manufacturer = "Samsung", Model = "SM-A125F", State = "device"
            });
            Assert(result.Availability == FactoryResetAvailability.OwnerMustCompleteOnPhone,
                "Authorized ADB should report the owner-completed recovery route.");
            Assert(!result.LaptopCanPerformWipe, "ADB recovery handoff must not claim laptop-side wipe.");
            Assert(result.NextStep.Contains("owner must select"), "Next step must explain owner action.");
        }

        private static void TestUnauthorizedAvailability()
        {
            var result = new ResetAvailabilityService().Check(new AndroidDevice {
                Manufacturer = "Samsung", Model = "SM-A125F", State = "unauthorized"
            });
            Assert(result.Availability == FactoryResetAvailability.NoVerifiedLaptopRoute,
                "Unauthorized ADB must not be reported as laptop reset available.");
            Assert(!result.LaptopCanPerformWipe, "Unauthorized ADB must never enable laptop wipe.");
        }

        private static void TestMissingIdentityAvailability()
        {
            var result = new ResetAvailabilityService().Check(new AndroidDevice {
                Manufacturer = "Unknown", Model = "", State = "offline"
            });
            Assert(result.Availability == FactoryResetAvailability.MoreIdentificationRequired,
                "Missing model must require more identification.");
            Assert(!result.LaptopCanPerformWipe, "Unknown identity must not enable reset.");
        }

        private static void TestFastbootReadiness()
        {
            var service = new ResetAvailabilityService();
            var locked = service.CheckFastboot(new FastbootResetPreflight("FB-123", "device-product", false));
            Assert(locked.Availability == FactoryResetAvailability.NoVerifiedLaptopRoute,
                "A locked or unconfirmed bootloader must not be marked ready.");
            Assert(!locked.LaptopCanPerformWipe, "A locked bootloader must never enable laptop wipe.");

            var ready = service.CheckFastboot(new FastbootResetPreflight("FB-123", "device-product", true));
            Assert(ready.Availability == FactoryResetAvailability.LaptopWipeAvailable,
                "A positively unlocked Fastboot device should expose the guarded wipe route.");
            Assert(ready.LaptopCanPerformWipe, "Ready Fastboot preflight should expose the existing guarded route.");
        }

        private static void TestFastbootReadyDoesNotClaimCompletion()
        {
            var ready = new ResetAvailabilityService().CheckFastboot(
                new FastbootResetPreflight("FB-123", "device-product", true));
            Assert(ready.Summary.Contains("already-unlocked"), "Readiness must describe the unlocked bootloader requirement.");
            Assert(ready.NextStep.Contains("not proof"), "Readiness must not claim that a reset has completed.");
        }

        private static void TestFastbootFailureOutput()
        {
            Assert(FastbootFactoryResetService.HasExplicitFailureResponse("FAILED (remote: 'not allowed')"),
                "Explicit Fastboot FAILED output must be detected.");
            Assert(FastbootFactoryResetService.HasExplicitFailureResponse("error: cannot erase userdata"),
                "Explicit Fastboot error output must be detected.");
            Assert(!FastbootFactoryResetService.HasExplicitFailureResponse("Erasing 'userdata' OKAY"),
                "Successful Fastboot output must not be classified as failure.");
        }

        private static void TestAdbFailureOutput()
        {
            Assert(AdbCommandRunner.HasExplicitFailureResponse("error: device unauthorized"),
                "ADB authorization errors must be detected.");
            Assert(AdbCommandRunner.HasExplicitFailureResponse("adb: error: device not found"),
                "ADB device errors must be detected.");
            Assert(!AdbCommandRunner.HasExplicitFailureResponse("rebooting into recovery"),
                "Normal ADB status output must not be classified as failure.");
        }

        private static void TestDifferentIdentityBlocked()
        {
            var identity = Identity();
            var otherIdentity = Identity();
            var service = new ResetExecutionService(new VerifiedResetProcedureRegistry(new[] { Procedure() }));
            ExpectInvalid(() => service.Execute(identity, Authorization(otherIdentity)));
        }

        private static void TestApkInstallerRejectsInvalidSerial()
        {
            string adbPath = Path.GetTempFileName();
            try
            {
                var installer = new AndroidAppInstaller(new AdbCommandRunner(adbPath));
                bool rejected = false;
                try { installer.InstallOrUpdate("-s;reboot", "missing.apk"); }
                catch (ArgumentException) { rejected = true; }
                Assert(rejected, "Invalid serial must be rejected before an ADB process is started.");
            }
            finally { File.Delete(adbPath); }
        }

        private static void TestApkInstallerRejectsNonApk()
        {
            string adbPath = Path.GetTempFileName();
            string packagePath = Path.GetTempFileName();
            try
            {
                var installer = new AndroidAppInstaller(new AdbCommandRunner(adbPath));
                bool rejected = false;
                try { installer.InstallOrUpdate("AUTHORIZED-DEVICE-01", packagePath); }
                catch (InvalidOperationException) { rejected = true; }
                Assert(rejected, "Non-APK files must be rejected before an ADB process is started.");
            }
            finally
            {
                File.Delete(adbPath);
                File.Delete(packagePath);
            }
        }

        private static void TestFirmwarePackageVerification()
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "test firmware payload", Encoding.UTF8);
                string hash;
                using (var sha = SHA256.Create())
                    hash = BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant();

                var result = new FirmwarePackageVerifier().Verify(
                    "SM-A125F", "SM-A125F", path, hash, "https://firmware.example.com/official-package");
                Assert(result.ChecksumMatched, "Expected checksum match.");
                Assert(result.Model == "SM-A125F", "Expected exact target model.");
                Assert(result.Summary.Contains("not proof of manufacturer signature"), "Must disclose limits of checksum verification.");
            }
            finally { File.Delete(path); }
        }

        private static void TestFirmwareModelMismatch()
        {
            string path = Path.GetTempFileName();
            try
            {
                File.WriteAllText(path, "payload", Encoding.UTF8);
                string hash;
                using (var sha = SHA256.Create())
                    hash = BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant();

                bool rejected = false;
                try
                {
                    new FirmwarePackageVerifier().Verify(
                        "SM-A125F", "SM-A127F", path, hash, "https://firmware.example.com/official-package");
                }
                catch (InvalidOperationException) { rejected = true; }
                Assert(rejected, "A different model must be blocked before any flash operation.");
            }
            finally { File.Delete(path); }
        }

        private sealed class FakeProcedure : IVerifiedResetProcedure
        {
            public string Manufacturer { get; set; }
            public string Model { get; set; }
            public string ProcedureId { get; set; }
            public string DocumentationUri { get; set; }
            public string ValidationRecord { get; set; }
            public string RequiredUsbMode { get; set; }
            public bool SupportsLaptopOnly { get; set; }
            public bool Executed { get; private set; }
            public bool VerifyCalled { get; private set; }
            public void Execute(ResetExecutionAuthorization authorization) { Executed = true; }
            public bool Verify(ResetExecutionAuthorization authorization) { VerifyCalled = true; return true; }
        }
    }
}