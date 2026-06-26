using AutoKeyboardMacro.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.Services
{
    public interface IHotkeyService
    {
        void Register(HotkeyBinding binding);

        void Execute(string deviceId, ushort keyCode);
    }
}
