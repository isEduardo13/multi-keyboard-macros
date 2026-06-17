using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.Models
{
    public class Macro
    {
        public string Key { get; set; } = "";
        public string ActionType { get; set; } = "";
        public string Value { get; set; } = "";

        public Macro() { }
        

        public Macro(string key, string actionType, string value){
            this.Key = key;
            this.ActionType = actionType;
            this.Value = value;
        }

    }

    
}
