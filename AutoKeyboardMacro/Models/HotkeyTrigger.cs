using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.Models
{
    public class HotkeyTrigger
    {
        public string DeviceId { get; set; } = string.Empty;

        public ushort KeyCode { get; set; }
    }
}
