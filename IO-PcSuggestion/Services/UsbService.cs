using IO_PcSuggestion.Models;

namespace IO_PcSuggestion.Services
{
    public class UsbService
    {
        public List<UsbDriveInfoDto> GetRemovableDrives()
        {
            var list = new List<UsbDriveInfoDto>();
            try
            {
                var drives = DriveInfo.GetDrives()
                    .Where(d => d.DriveType == DriveType.Removable);

                foreach (var d in drives)
                {
                    list.Add(new UsbDriveInfoDto
                    {
                        DriveLetter = d.Name.TrimEnd('\\'), 
                        VolumeLabel = d.IsReady ? d.VolumeLabel : "",
                        TotalSizeBytes = d.IsReady ? d.TotalSize : 0,
                        FreeSpaceBytes = d.IsReady ? d.AvailableFreeSpace : 0,
                        IsReady = d.IsReady
                    });
                }
            }
            catch
            {
                
            }
            return list.OrderBy(d => d.DriveLetter).ToList();
        }

        public (bool success, string message) EjectDrive(string driveLetter)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(driveLetter))
                    return (false, "Drive letter is empty.");

                var d = driveLetter.Trim().ToUpperInvariant();
                if (d.Length == 1) d += ":"; 
                if (d.Length == 2 && d[1] == ':') {  }
                else if (d.Length == 3 && d[1] == ':' && (d[2] == '\\' || d[2] == '/')) d = d.Substring(0, 2);
                else return (false, "Invalid drive letter format.");

                var di = DriveInfo.GetDrives().FirstOrDefault(x => string.Equals(x.Name.TrimEnd('\\'), d, StringComparison.OrdinalIgnoreCase));
                if (di == null) return (false, "Drive not found on system.");
                if (di.DriveType != DriveType.Removable) return (false, "Drive is not a removable USB drive.");
                if (!di.IsReady) return (false, "Drive not ready. Close any open files and try again.");

                var ok = UsbEject.TryEjectDrive(d, out string msg);
                return (ok, msg);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
