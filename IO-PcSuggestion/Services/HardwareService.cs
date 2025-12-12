using System.Diagnostics;
using System.Management;

namespace IO_PcSuggestion.Services
{
    public class HardwareService
    {
        public double GetTotalRamInGB()
        {
            try
            {
                var searcher = new ManagementObjectSearcher("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem");
                foreach (ManagementObject mo in searcher.Get())
                {
                    var v = Convert.ToDouble(mo["TotalPhysicalMemory"]);
                    return Math.Round(v / (1024 * 1024 * 1024), 2);
                }
            }
            catch { }
            return 0;
        }
        
        public float GetCpuUsagePercent()
        {
            try
            {
                using var pc = new PerformanceCounter("Processor", "% Processor Time", "_Total", true);
                _ = pc.NextValue();
                System.Threading.Thread.Sleep(500);
                return pc.NextValue();
            }
            catch
            {
                return 0;
            }
        }
        public long GetFreeDiskSpaceBytes(string driveLetter = "C")
        {
            try
            {
                var di = new System.IO.DriveInfo(driveLetter);
                return di.AvailableFreeSpace;
            }
            catch
            {
                return 0;
            }
        }

        public float GetGpuUsagePercent()
        {
            try
            {
                var searcher = new ManagementObjectSearcher(
                    "root\\CIMV2",
                    "SELECT UtilizationPercentage FROM Win32_PerfFormattedData_GPUPerformanceCounters_GPUEngine");

                float total = 0;
                int count = 0;

                foreach (ManagementObject obj in searcher.Get())
                {
                    if (obj["UtilizationPercentage"] != null)
                    {
                        total += Convert.ToSingle(obj["UtilizationPercentage"]);
                        count++;
                    }
                }

                if (count == 0) return 0;

                return total / count; 
            }
            catch
            {
                return 0;
            }
        }

        public float GetRamUsagePercent()
        {
            try
            {
                var wmi = new ManagementObjectSearcher("SELECT FreePhysicalMemory, TotalVisibleMemorySize FROM Win32_OperatingSystem");
                foreach (ManagementObject obj in wmi.Get())
                {
                    float free = Convert.ToSingle(obj["FreePhysicalMemory"]);
                    float total = Convert.ToSingle(obj["TotalVisibleMemorySize"]);
                    float usedPercent = ((total - free) / total) * 100;
                    return usedPercent;
                }
            }
            catch { }

            return 0;
        }



        public string RecommendHardwareUpgrade()
        {
            double ram = GetTotalRamInGB();
            float cpu = GetCpuUsagePercent();
            long freeBytes = GetFreeDiskSpaceBytes("C");
            double freeGB = Math.Round(freeBytes / (1024.0 * 1024.0 * 1024.0), 2);

            if (ram < 8)
                return "RAM کمتر از 8GB است — ارتقا RAM به 8GB یا 16GB پیشنهاد می‌شود.";

            if (cpu > 80)
                return "استفاده CPU بالاست—بررسی فرآیندهای پس‌زمینه یا ارتقای پردازنده (یا تعداد هسته) پیشنهاد می‌شود.";

            if (freeGB < 20)
                return "فضای دیسک C کمتر از 20GB است — پاکسازی یا افزایش فضا پیشنهاد می‌شود.";

            return "سخت‌افزار به نظر مناسب می‌رسد.";
        }

    }
}
