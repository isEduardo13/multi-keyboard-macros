using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.Models
{
    public class KeyboardDevice
    {
        public String Name { get; set; } = string.Empty;

        public String DeviceId { get; set; } = string.Empty;

        public String Manufacturer { get; set; } = string.Empty;

        public string Vid { get; set; } = string.Empty;

        public string Pid { get; set; } = string.Empty;

        public bool IsMacroKeyboard { get; set; }

        public nint DeviceHandle { get; set; }


        public KeyboardDevice(string name, string deviceId, string manufacturer,bool isMacroKeyboard, nint deviceHandle, string vid, string pid) { 
            this.Name = name;
            this.Manufacturer = manufacturer;
            this.DeviceId = deviceId;
            this.IsMacroKeyboard = isMacroKeyboard;
            this.DeviceHandle = deviceHandle;
            this.Vid = vid;
            this.Pid = pid;
         
        
        }

        public KeyboardDevice()
        {
        }
    }
}
