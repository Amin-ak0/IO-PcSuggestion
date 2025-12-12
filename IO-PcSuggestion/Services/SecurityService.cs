using System.Management;

namespace IO_PcSuggestion.Services
{
    public class SecurityService
    {
        public bool IsWindowsFirewallEnabled()
        {
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "netsh",
                    Arguments = "advfirewall show allprofiles",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var p = System.Diagnostics.Process.Start(psi);
                string output = p.StandardOutput.ReadToEnd();
                p.WaitForExit();

                return output.Contains("State ON", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }
        public List<string> GetInstalledAntivirusProducts()
        {
            var list = new List<string>();
            try
            {
                var scope = new ManagementScope(@"\\.\root\SecurityCenter2");
                var q = new ObjectQuery("SELECT displayName FROM AntiVirusProduct");
                using var searcher = new ManagementObjectSearcher(scope, q);
                foreach (ManagementObject mo in searcher.Get())
                {
                    var name = mo["displayName"]?.ToString();
                    if (!string.IsNullOrEmpty(name)) list.Add(name);
                }
            }
            catch
            {
            }
            return list;
        }
        public List<string> GetSecurityRecommendations()
        {
            var recs = new List<string>();
            if (!IsWindowsFirewallEnabled())
                recs.Add("فایروال ویندوز غیرفعال است — فعال‌سازی توصیه می‌شود.");

            var av = GetInstalledAntivirusProducts();
            if (av.Count == 0)
                recs.Add("هیچ آنتی‌ویروسی در Security Center ثبت نشده — نصب یک آنتی‌ویروس معتبر توصیه می‌شود.");
            else
                recs.Add($"آنتی‌ویروس‌های نصب‌شده: {string.Join(", ", av)}");

            recs.Add("مطمئن شوید سیستم‌های بروز‌رسانی ویندوز فعال و به‌روز هستند.");
            return recs;
        }
    }
}
