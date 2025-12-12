using IO_PcSuggestion.Models;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Text.RegularExpressions;

namespace IO_PcSuggestion.Services
{
    public class PortService
    {
        public List<PortInfo> GetOpenTcpPortsWithProcess()
        {
            var results = new List<PortInfo>();

            var ipProps = IPGlobalProperties.GetIPGlobalProperties();
            var tcpListeners = ipProps.GetActiveTcpListeners(); 

            var netstatMap = ParseNetstat();

            foreach (var endpoint in tcpListeners)
            {
                int port = endpoint.Port;
                int? pid = null;
                string? pname = null;

                if (netstatMap.TryGetValue(port, out var pidList) && pidList.Any())
                {
                    pid = pidList.First();
                    try
                    {
                        pname = Process.GetProcessById(pid.Value).ProcessName;
                    }
                    catch { pname = null; }
                }

                results.Add(new PortInfo { Port = port, ProcessId = pid, ProcessName = pname });
            }

            return results.OrderBy(p => p.Port).ToList();
        }

        private Dictionary<int, List<int>> ParseNetstat()
        {
            var dict = new Dictionary<int, List<int>>();

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "netstat",
                    Arguments = "-ano -p tcp",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var p = Process.Start(psi);
                string output = p.StandardOutput.ReadToEnd();
                p.WaitForExit();

                var lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var line in lines)
                {

                    var parts = Regex.Split(line.Trim(), @"\s+");
                    if (parts.Length >= 5 && parts[0].StartsWith("TCP", StringComparison.OrdinalIgnoreCase))
                    {
                        var local = parts[1];
                        var state = parts.Length >= 4 ? parts[3] : "";
                        var pidStr = parts.Last();

                        if (local.Contains(":") && int.TryParse(pidStr, out int pid))
                        {
                            var localPortStr = local.Substring(local.LastIndexOf(':') + 1);
                            if (int.TryParse(localPortStr, out int port))
                            {
                                if (!dict.ContainsKey(port)) dict[port] = new List<int>();
                                if (!dict[port].Contains(pid)) dict[port].Add(pid);
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            return dict;
        }

        public bool KillProcessUsingPort(int port, out string message)
        {
            message = "";
            var map = ParseNetstat();
            if (!map.TryGetValue(port, out var pids) || pids.Count == 0)
            {
                message = "No process found owning port.";
                return false;
            }

            var pid = pids.First();
            try
            {
                var proc = Process.GetProcessById(pid);
                proc.Kill(true);
                message = $"Process {proc.ProcessName} (PID {pid}) killed.";
                return true;
            }
            catch (Exception ex)
            {
                message = $"Failed to kill process: {ex.Message}";
                return false;
            }
        }
    }
}
