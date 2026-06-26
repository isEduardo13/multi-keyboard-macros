using AutoKeyboardMacro.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.Services
{
    public interface IKeyboardDetectionService
    {
        List<KeyboardDevice> GetConnectedKeyboards();

        void UpdateHandleCache(IEnumerable<KeyboardDevice> keyboards);
        KeyboardDevice? GetKeyboardByHandle(nint handle);
    }
}
