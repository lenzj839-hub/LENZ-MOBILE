namespace LenzMobile.Android
{
    public sealed class AndroidDevice
    {
        public string Serial { get; set; }
        public string State { get; set; }
        public string Model { get; set; }
        public string Manufacturer { get; set; }
        public string Product { get; set; }
        public string AndroidVersion { get; set; }
        public string SdkVersion { get; set; }
        public string BuildFingerprint { get; set; }
        public string SecurityPatch { get; set; }

        public bool IsAuthorized
        {
            get { return State == "device"; }
        }
    }
}
