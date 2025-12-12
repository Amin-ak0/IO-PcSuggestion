using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;

namespace IO_PcSuggestion.Services
{
    public static class UsbEject
    {
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        static extern SafeFileHandle CreateFile(
            string lpFileName,
            uint dwDesiredAccess,
            uint dwShareMode,
            IntPtr lpSecurityAttributes,
            uint dwCreationDisposition,
            uint dwFlagsAndAttributes,
            IntPtr hTemplateFile);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool DeviceIoControl(
            SafeFileHandle hDevice,
            uint dwIoControlCode,
            IntPtr lpInBuffer,
            uint nInBufferSize,
            IntPtr lpOutBuffer,
            uint nOutBufferSize,
            out uint lpBytesReturned,
            IntPtr lpOverlapped);

        const uint GENERIC_READ = 0x80000000;
        const uint FILE_SHARE_READ = 0x00000001;
        const uint FILE_SHARE_WRITE = 0x00000002;
        const uint OPEN_EXISTING = 3;

        const uint FSCTL_LOCK_VOLUME = 0x00090018;
        const uint FSCTL_DISMOUNT_VOLUME = 0x00090020;
        const uint IOCTL_STORAGE_MEDIA_REMOVAL = 0x002D4804;
        const uint IOCTL_STORAGE_EJECT_MEDIA = 0x002D4808;

        private static IntPtr MakeAllowRemovalBuffer()
        {
            var buf = Marshal.AllocHGlobal(4);
            Marshal.WriteInt32(buf, 0); 
            return buf;
        }

        public static bool TryEjectDrive(string driveLetter, out string message)
        {
            message = "";
            try
            {
                if (string.IsNullOrWhiteSpace(driveLetter))
                {
                    message = "Invalid drive letter.";
                    return false;
                }

                var d = driveLetter.Trim();
                if (d.Length == 2 && d[1] == ':') {  }
                else if (d.Length == 3 && d[1] == ':' && (d[2] == '\\' || d[2] == '/')) d = d.Substring(0, 2);
                else
                {
                    message = "Drive letter must be like 'E:' or 'E:\\'.";
                    return false;
                }

                string path = @"\\.\" + d;

                using var handle = CreateFile(path, GENERIC_READ, FILE_SHARE_READ | FILE_SHARE_WRITE, IntPtr.Zero, OPEN_EXISTING, 0, IntPtr.Zero);

                if (handle.IsInvalid)
                {
                    int err = Marshal.GetLastWin32Error();
                    message = $"CreateFile failed (Err {err}).";
                    return false;
                }

                uint bytesReturned;

                bool ok = DeviceIoControl(handle, FSCTL_LOCK_VOLUME, IntPtr.Zero, 0, IntPtr.Zero, 0, out bytesReturned, IntPtr.Zero);

                bool dism = DeviceIoControl(handle, FSCTL_DISMOUNT_VOLUME, IntPtr.Zero, 0, IntPtr.Zero, 0, out bytesReturned, IntPtr.Zero);

                IntPtr allowBuf = MakeAllowRemovalBuffer();
                try
                {
                    bool allow = DeviceIoControl(handle, IOCTL_STORAGE_MEDIA_REMOVAL, allowBuf, 4, IntPtr.Zero, 0, out bytesReturned, IntPtr.Zero);
                }
                finally
                {
                    Marshal.FreeHGlobal(allowBuf);
                }

                bool eject = DeviceIoControl(handle, IOCTL_STORAGE_EJECT_MEDIA, IntPtr.Zero, 0, IntPtr.Zero, 0, out bytesReturned, IntPtr.Zero);

                if (eject)
                {
                    message = "Eject succeeded.";
                    return true;
                }
                else
                {
                    int err = Marshal.GetLastWin32Error();
                    message = $"Eject failed (Err {err}). Lock:{ok} Dismount:{dism}";
                    return false;
                }
            }
            catch (Exception ex)
            {
                message = "Exception: " + ex.Message;
                return false;
            }
        }
    }
}
