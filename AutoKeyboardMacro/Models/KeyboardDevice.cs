using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AutoKeyboardMacro.Models
{
    public class KeyboardDevice
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = string.Empty;

        public string DeviceId { get; set; } = string.Empty;

        public string Manufacturer { get; set; } = string.Empty;

        public string Vid { get; set; } = string.Empty;

        public string Pid { get; set; } = string.Empty;

        public bool IsEnabled { get; set; } = true;

        public nint DeviceHandle { get; set; }

        public List<Profile> Profiles { get; set; } = [];

        public ObservableCollection<HotkeyBinding>  Hotkeys { get; set; } = new();


        public KeyboardDevice()
        {
        }
    }
}
