using AutoKeyboardMacro.Models;
using System;
using System.Collections.Generic;
using System.Text;
using AutoKeyboardMacro.Interop;

namespace AutoKeyboardMacro.Services
{
    public class KeyboardDetectionService : IKeyboardDetectionService
    {
      

        public Task<List<KeyboardDevice>> GetKeyboardsAsync()
        {
            var devices = RawInputNative.GetDevices();


            var keyboards = devices
    .Where(d => RawInputNative.IsRealKeyboard(d.hDevice))
    .Select(d =>
    {
        var name = RawInputNative.GetDeviceName(d.hDevice);

        return new KeyboardDevice
        {
            Name = RawInputNative.FormatDeviceName(name),
            Manufacturer = "Unknown",
            DeviceId = d.hDevice.ToString(),
        };
    })
    .ToList();

            return Task.FromResult(keyboards);
        }


    }
}
