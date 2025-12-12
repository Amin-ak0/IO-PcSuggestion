namespace IO_PcSuggestion.Models
{
    public class DeviceInfo
    {
        public List<string> USB { get; set; } = new List<string>();
        public List<string> Keyboards { get; set; } = new List<string>();
        public List<string> Mice { get; set; } = new List<string>();
        public List<string> HID { get; set; } = new List<string>();
    }
}
