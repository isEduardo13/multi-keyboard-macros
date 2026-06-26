using AutoKeyboardMacro.Interop;
using AutoKeyboardMacro.Models;
using AutoKeyboardMacro.repository;
using AutoKeyboardMacro.utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.Services
{
    public class KeyboardDetectionService : IKeyboardDetectionService
    {
      
        private readonly Dictionary<nint, KeyboardDevice> _handleMap = new();

       
        public List<KeyboardDevice> GetConnectedKeyboards()
        {
            var devices = RawInputNative.GetDevices();

            return devices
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
        }

     
        public void UpdateHandleCache(IEnumerable<KeyboardDevice> keyboards)
        {
            _handleMap.Clear();
            foreach (var kb in keyboards)
                _handleMap[kb.DeviceHandle] = kb;
        }

        public KeyboardDevice? GetKeyboardByHandle(nint handle)
        {
            _handleMap.TryGetValue(handle, out var kb);
            return kb;
        }
    }

}