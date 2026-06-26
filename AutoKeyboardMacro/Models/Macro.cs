using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.Models
{
    public class Macro
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = string.Empty;

        public List<MacroStep> Steps { get; set; } = [];
    }
}
    