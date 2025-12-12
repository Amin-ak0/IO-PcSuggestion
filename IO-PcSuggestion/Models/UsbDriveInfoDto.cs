namespace IO_PcSuggestion.Models
{
    public class UsbDriveInfoDto
    {
        public string DriveLetter { get; set; } = "";
        public string VolumeLabel { get; set; } = "";
        public long TotalSizeBytes { get; set; }
        public long FreeSpaceBytes { get; set; }
        public bool IsReady { get; set; }
    }
}
