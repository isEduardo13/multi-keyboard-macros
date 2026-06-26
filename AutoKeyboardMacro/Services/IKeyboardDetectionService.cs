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
        void RebuildHandleCache(IEnumerable<KeyboardDevice> keyboards);

        void AddToHandleCache(KeyboardDevice keyboard);
        KeyboardDevice? GetKeyboardByHandle(nint handle);

        KeyboardDevice? GetKeyboardByVidPid(string vid, string pid);
    }
}
