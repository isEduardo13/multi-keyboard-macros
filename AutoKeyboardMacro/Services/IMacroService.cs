using AutoKeyboardMacro.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.Services
{
    public interface IMacroService
    {

        void RegisterMacro(Macro macro);

        void Execute(string deviceId, ushort keyCode);


        void ExecuteAction(Macro macro);
    }
}
