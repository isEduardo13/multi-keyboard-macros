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

                    return new { rawName, info, d.hDevice };
                })
              
                .Where(d => d.rawName.Contains("MI_00", StringComparison.OrdinalIgnoreCase))
                .Select(d => new KeyboardDevice
                {
                    Name = d.info.FriendlyName,
                    Manufacturer = d.info.Vendor,
                    Vid = d.info.Vid,
                    Pid = d.info.Pid,
                    DeviceId = d.rawName,
                    DeviceHandle = d.hDevice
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

        public void RebuildHandleCache(IEnumerable<KeyboardDevice> keyboards)
        {
            _handleMap.Clear();
            foreach (var kb in keyboards)
                _handleMap[kb.DeviceHandle] = kb;
        }

        public void AddToHandleCache(KeyboardDevice keyboard)
        {
            _handleMap[keyboard.DeviceHandle] = keyboard;
        }
        public KeyboardDevice? GetKeyboardByVidPid(string vid, string pid)
        {
            return _handleMap.Values.FirstOrDefault(k => k.Vid == vid && k.Pid == pid);
        }
    }

}