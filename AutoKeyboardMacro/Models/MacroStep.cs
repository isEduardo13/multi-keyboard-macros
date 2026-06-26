using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.Models
{
    public class MacroStep
    {
        public int Order { get; set; }

        public MacroActionType ActionType { get; set; }

        public string Value { get; set; } = string.Empty;

        public int DelayMs { get; set; }
    }
}
