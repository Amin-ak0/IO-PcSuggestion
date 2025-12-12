using IO_PcSuggestion.Models;
using System.Management;

namespace IO_PcSuggestion.Services
{
    public class DeviceService
    {
        public DeviceInfo GetConnectedDevices()
        {
            var info = new DeviceInfo();
            info.USB = GetUsbDevices();
            info.Keyboards = GetKeyboards();
            info.Mice = GetMice();
            info.HID = GetHIDDevices();
            return info;
        }

        private List<string> GetUsbDevices()
        {
            var list = new List<string>();
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE PNPClass='USB'");
                foreach (ManagementObject device in searcher.Get())
                {
                    var name = device["Name"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(name)) list.Add(name);
                }
            }
            catch
            {
                // ignore errors (permission/namespace issues)
            }
            return list;
        }

        private List<string> GetKeyboards()
        {
            var list = new List<string>();
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Keyboard");
                foreach (ManagementObject mo in searcher.Get())
                {
                    var name = mo["Name"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(name)) list.Add(name);
                }
            }
            catch { }
            return list;
        }

        private List<string> GetMice()
        {
            var list = new List<string>();
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PointingDevice");
                foreach (ManagementObject mo in searcher.Get())
                {
                    var name = mo["Name"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(name)) list.Add(name);
                }
            }
            catch { }
            return list;
        }

        private List<string> GetHIDDevices()
        {
            var list = new List<string>();
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE PNPClass='HIDClass'");
                foreach (ManagementObject mo in searcher.Get())
                {
                    var name = mo["Name"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(name)) list.Add(name);
                }
            }
            catch { }
            return list;
        }
    }
}
