using IO_PcSuggestion.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IO_PcSuggestion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemController : ControllerBase
    {
        private readonly PortService _portService;
        private readonly HardwareService _hardwareService;
        private readonly SecurityService _securityService;
        private readonly DeviceService _deviceService;
        private readonly UsbService _usbService;

        public SystemController(PortService portService, HardwareService hardwareService, SecurityService securityService, DeviceService deviceService, UsbService usbService)
        {
            _portService = portService;
            _hardwareService = hardwareService;
            _securityService = securityService;
            _deviceService = deviceService;
            _usbService = usbService;
        }

        [HttpGet("ports")]
        public IActionResult GetPorts()
        {
            var ports = _portService.GetOpenTcpPortsWithProcess();
            return Ok(ports);
        }

        [HttpPost("ports/kill/{port}")]
        public IActionResult KillPort(int port)
        {
            if (!_portService.KillProcessUsingPort(port, out string msg))
                return BadRequest(new { success = false, message = msg });

            return Ok(new { success = true, message = msg });
        }

        [HttpGet("hardware")]
        public IActionResult GetHardware()
        {
            var ram = _hardwareService.GetTotalRamInGB();
            var cpu = _hardwareService.GetCpuUsagePercent();
            var gpu = _hardwareService.GetGpuUsagePercent();
            var ramPercent = _hardwareService.GetRamUsagePercent();
            var freeBytes = _hardwareService.GetFreeDiskSpaceBytes("C");
            var recommendation = _hardwareService.RecommendHardwareUpgrade();

            return Ok(new 
            { ramGb = ram, cpuPercent = cpu, gpuPercent = gpu, ramUsage = ramPercent , freeDiskBytes = freeBytes, recommendation });
        }

        [HttpGet("security")]
        public IActionResult GetSecurity()
        {
            var recs = _securityService.GetSecurityRecommendations();
            return Ok(recs);
        }

        [HttpGet("devices")]
        public IActionResult GetDevices()
        {
            var devices = _deviceService.GetConnectedDevices();
            return Ok(devices);
        }

        [HttpGet("usb")]
        public IActionResult GetUsbDrives()
        {
            var drives = _usbService.GetRemovableDrives();
            return Ok(drives);
        }

        [HttpPost("usb/eject")]
        public IActionResult EjectUsb([FromQuery] string drive)
        {
            var (success, message) = _usbService.EjectDrive(drive);
            if (!success) return BadRequest(new { success = false, message });
            return Ok(new { success = true, message });
        }

    }
}
