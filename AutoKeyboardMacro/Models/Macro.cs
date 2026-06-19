using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.Models
{
    public class Macro
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string DeviceId { get; set; } = string.Empty;

        public ushort KeyCode { get; set; }

        public string ActionType { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;

          

    }

    
}
