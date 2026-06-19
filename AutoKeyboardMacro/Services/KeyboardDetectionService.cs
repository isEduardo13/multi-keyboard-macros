using AutoKeyboardMacro.Interop;
using AutoKeyboardMacro.Models;
using AutoKeyboardMacro.utils;
using System;
using System.Collections.Generic;
using System.Text;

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
        var rawName = RawInputNative.GetDeviceName(d.hDevice);

        var info = DeviceNameFormatter.ParseDevice(rawName);

        return new KeyboardDevice
        {
            Name = info.FriendlyName,
            Manufacturer = info.Vendor,
            Vid = info.Vid,
            Pid = info.Pid,

            DeviceId = rawName,
            DeviceHandle = d.hDevice
        };
    })
    .ToList();

            return Task.FromResult(keyboards);
        }


    }
}
