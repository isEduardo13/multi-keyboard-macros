using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace AutoKeyboardMacro.Interop
{
    public static class RawInputNative
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct RAWINPUTDEVICELIST
        {
            public nint hDevice;
            public uint dwType;
        }

        public const uint RIM_TYPEMOUSE = 0;
        public const uint RIM_TYPEKEYBOARD = 1;
        public const uint RIM_TYPEHID = 2;
        public const uint RIDI_DEVICENAME = 0x20000007;
        public const uint RIDI_DEVICEINFO = 0x2000000b;
        public const ushort HID_USAGE_PAGE_GENERIC = 0x01;
        public const ushort HID_USAGE_KEYBOARD = 0x06;

        [StructLayout(LayoutKind.Sequential)]
        public struct RID_DEVICE_INFO
        {
            public uint cbSize;
            public uint dwType;
             public RID_DEVICE_INFO_KEYBOARD  keyboard;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RID_DEVICE_INFO_KEYBOARD
        {
            public uint dwType;
            public uint dwSubType;
            public uint dwKeyboardMode;
            public uint dwNumberOfFunctionKeys;
            public uint dwNumberOfIndicators;
            public uint dwNumberOfKeysTotal;
        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint GetRawInputDeviceList(IntPtr pRawInputDeviceList,ref uint puiNumDevices,uint cbSize);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint GetRawInputDeviceInfo(nint hDevice,uint uiCommand,IntPtr pData,ref uint pcbSize);
        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint GetRawInputDeviceInfo( nint hDevice,uint uiCommand,ref RID_DEVICE_INFO pData,ref uint pcbSize);


        public static RID_DEVICE_INFO GetDeviceInfo(nint hDevice)
        {
            uint size = (uint)Marshal.SizeOf<RID_DEVICE_INFO>();

            RID_DEVICE_INFO info = new()
            {
                cbSize = size
            };

            GetRawInputDeviceInfo(
                hDevice,
                RIDI_DEVICEINFO,
                ref info,
                ref size);

            return info;
        }

        public static List<RAWINPUTDEVICELIST> GetDevices()
        {
            uint deviceCount = 0;

            // 1. obtener tamaño
            GetRawInputDeviceList(
                IntPtr.Zero,
                ref deviceCount,
                (uint)Marshal.SizeOf<RAWINPUTDEVICELIST>());

            if (deviceCount == 0)
                return new List<RAWINPUTDEVICELIST>();

            // 2. reservar memoria
            int size = Marshal.SizeOf<RAWINPUTDEVICELIST>();
            IntPtr buffer = Marshal.AllocHGlobal((int)(size * deviceCount));

            try
            {
                // 3. obtener datos reales
                uint result = GetRawInputDeviceList(
                    buffer,
                    ref deviceCount,
                    (uint)size);

                if (result == uint.MaxValue)
                    throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());

                var devices = new List<RAWINPUTDEVICELIST>();

                for (int i = 0; i < deviceCount; i++)
                {
                    IntPtr current = IntPtr.Add(buffer, i * size);
                    var device = Marshal.PtrToStructure<RAWINPUTDEVICELIST>(current);
                    devices.Add(device);
                }

                return devices;
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }
        public static string GetDeviceName(nint hDevice)
        {
            uint size = 0;

            GetRawInputDeviceInfo(
                hDevice,
                RIDI_DEVICENAME,
                IntPtr.Zero,
                ref size);

            if (size == 0)
                return string.Empty;

            IntPtr buffer = Marshal.AllocHGlobal((int)size);

            try
            {
                GetRawInputDeviceInfo(
                    hDevice,
                    RIDI_DEVICENAME,
                    buffer,
                    ref size);

                return Marshal.PtrToStringAnsi(buffer) ?? string.Empty;
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }
        public static (string vid, string pid)? ExtractVidPid(string devicePath)
        {
            var match = Regex.Match(devicePath, @"VID_([0-9A-Fa-f]{4}).*PID_([0-9A-Fa-f]{4})");

            if (!match.Success)
                return null;

            return (match.Groups[1].Value, match.Groups[2].Value);
        }

        public static string GetVendorName(string vid)
        {
            return vid switch
            {
                "046D" => "Logitech",
                "258A" => "InfoLess",
                "1A2C" => "Generic",
                _ => "Desconocido" 
            };
        }

            public static string FormatDeviceName(string devicePath)
            {
                // 1. Intentar extraer el VID y PID si es un dispositivo USB real
                var parsed = ExtractVidPid(devicePath);

                if (parsed is not null)
                {
                    // Si encuentras el VID, puedes usar también tu función GetVendorName
                    string vendorName = GetVendorName(parsed.Value.vid);
                    return $"{vendorName} (PID: {parsed.Value.pid})";
                }

                // 2. Si no tiene VID/PID, manejar los dispositivos virtuales/sintéticos de Windows
                if (devicePath.Contains("Microsoft Keyboard RID", StringComparison.OrdinalIgnoreCase))
                {
                    return "Teclado Estándar de Windows (Sintético)";
                }
                if (devicePath.Contains("Microsoft Mouse RID", StringComparison.OrdinalIgnoreCase))
                {
                    return "Mouse Estándar de Windows (Sintético)";
                }
                if (devicePath.StartsWith(@"\\?\Root#", StringComparison.OrdinalIgnoreCase))
                {
                    return "Dispositivo Virtual del Sistema";
                }

                // 3. Si de plano es otra cosa rara, limpiar los caracteres de control \\?\ para que sea más legible
                return devicePath.Replace(@"\\?\", "");
            }
        public static bool IsRealKeyboard(nint hDevice)
        {
            var info = RawInputNative.GetDeviceInfo(hDevice);

            const uint RIM_TYPEKEYBOARD = 1;

            return info.dwType == RIM_TYPEKEYBOARD;
        }

        public static string GetGroupKey(string devicePath)
        {
            var match = Regex.Match(devicePath, @"VID_([0-9A-Fa-f]{4}).*PID_([0-9A-Fa-f]{4})");

            if (!match.Success)
                return devicePath;

            return $"{match.Groups[1].Value}:{match.Groups[2].Value}";
        }


    }
}
