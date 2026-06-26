using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.Models
{
    public class Profile
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; }

        public List<HotkeyBinding> Hotkeys { get; set; } = [];
    }
}
