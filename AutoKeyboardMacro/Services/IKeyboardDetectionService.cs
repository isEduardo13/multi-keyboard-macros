using AutoKeyboardMacro.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.Services
{
    public interface IKeyboardDetectionService
    {
        Task<List<KeyboardDevice>> GetKeyboardsAsync();
    }
}
