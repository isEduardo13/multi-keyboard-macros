using AutoKeyboardMacro.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.repository
{
    public interface IKeyboardRepository
    {
        Task<List<KeyboardDevice>> GetAllAsync();

        KeyboardDevice? GetByDeviceId(string deviceId);

       Task SaveAsync(KeyboardDevice keyboard);

        void Delete(Guid id);
    }
}
