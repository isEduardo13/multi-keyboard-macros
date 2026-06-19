using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.Models
{
    public class DeviceInfo
    {
        public string Vendor { get; set; } = string.Empty;

        public string Vid { get; set; } = string.Empty;

        public string Pid { get; set; } = string.Empty;

        public string FriendlyName { get; set; } = string.Empty;
    }
}
