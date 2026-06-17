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

        public bool IsMacroKeyboard { get; set; }


        public KeyboardDevice(string name, string deviceId, string manufacturer,string type) { 
            this.Name = name;
            this.Manufacturer = manufacturer;
            this.DeviceId = deviceId;
         
        
        }

        public KeyboardDevice()
        {
        }
    }
}
