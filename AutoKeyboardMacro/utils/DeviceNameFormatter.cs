using AutoKeyboardMacro.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace AutoKeyboardMacro.utils
{
    public  class DeviceNameFormatter
    {
        private static readonly Dictionary<string, string> KnownVendors = new(StringComparer.OrdinalIgnoreCase)
        {
            ["045E"] = "Microsoft",
            ["046D"] = "Logitech",
            ["0451"] = "Texas Instruments",
            ["04D9"] = "Holtek",
            ["1532"] = "Razer",
            ["1B1C"] = "Corsair",
            ["258A"] = "Sinowealth",
            ["28DE"] = "Valve",
            ["04F2"] = "Chicony",
            ["0C45"] = "Sonix",
            ["0483"] = "STMicroelectronics",
            ["2516"] = "Cooler Master",
            ["1E7D"] = "ROCCAT",
        };
        private static readonly (string Pattern, string FriendlyName, StringComparison Comp)[] SyntheticPatterns =
           [
               (@"\\?\Root#RDP_KBD",  "Teclado RDP (Escritorio Remoto)",       StringComparison.OrdinalIgnoreCase),
                (@"\\?\Root#RDP_MOU",  "Mouse RDP (Escritorio Remoto)",         StringComparison.OrdinalIgnoreCase),
                ("Microsoft Keyboard RID", "Teclado Estándar de Windows",       StringComparison.OrdinalIgnoreCase),
                ("Microsoft Mouse RID",    "Mouse Estándar de Windows",         StringComparison.OrdinalIgnoreCase),
                ("ACPI#",                  "Dispositivo ACPI / Integrado",      StringComparison.OrdinalIgnoreCase),
                (@"\\?\Root#",             "Dispositivo Virtual del Sistema",   StringComparison.OrdinalIgnoreCase),
            ];

        public static string FormatDeviceName(string? devicePath)
        {
            if (string.IsNullOrWhiteSpace(devicePath))
                return "Dispositivo Desconocido";

          
            string? vid = ExtractHexGroup(devicePath, @"VID_([0-9A-Fa-f]{4})");
            string? pid = ExtractHexGroup(devicePath, @"PID_([0-9A-Fa-f]{4})");

            if (vid is not null && pid is not null)
            {
                string vendor = KnownVendors.TryGetValue(vid, out string? name)
                    ? name
                    : $"VID {vid.ToUpper()}";

                return $"{vendor} — PID {pid.ToUpper()}";
            }

          
            foreach (var (pattern, friendlyName, comp) in SyntheticPatterns)
            {
                if (devicePath.Contains(pattern, comp))
                    return friendlyName;
            }

           
            return SanitizePath(devicePath);
        }

        public static DeviceInfo ParseDevice(string? devicePath)
        {
            if (string.IsNullOrWhiteSpace(devicePath))
            {
                return new DeviceInfo
                {
                    Vendor = "Desconocido",
                    FriendlyName = "Dispositivo Desconocido"
                };
            }

            string? vid = ExtractHexGroup(devicePath, @"VID_([0-9A-Fa-f]{4})");
            string? pid = ExtractHexGroup(devicePath, @"PID_([0-9A-Fa-f]{4})");

            if (vid is not null && pid is not null)
            {
                string vendor = KnownVendors.TryGetValue(vid, out string? name)
                    ? name
                    : "Desconocido";

                return new DeviceInfo
                {
                    Vendor = vendor,
                    Vid = vid.ToUpper(),
                    Pid = pid.ToUpper(),
                    FriendlyName = $"{vendor} ({vid.ToUpper()}:{pid.ToUpper()})"
                };
            }

            foreach (var (pattern, friendlyName, comp) in SyntheticPatterns)
            {
                if (devicePath.Contains(pattern, comp))
                {
                    return new DeviceInfo
                    {
                        Vendor = "Sistema",
                        FriendlyName = friendlyName
                    };
                }
            }

            return new DeviceInfo
            {
                Vendor = "Desconocido",
                FriendlyName = SanitizePath(devicePath)
            };
        }

        private static string? ExtractHexGroup(string input, string pattern)
        {
            var match = Regex.Match(input, pattern, RegexOptions.IgnoreCase);
            return match.Success ? match.Groups[1].Value.ToUpper() : null;
        }

  
        private static string SanitizePath(string path)
        {
         
            path = Regex.Replace(path, @"^\\\\\?\\|^\\\\\.\\", string.Empty);

            path = path.Replace('#', ' ').Replace("  ", " ").Trim();

        
            return path.Length > 0
                ? char.ToUpper(path[0]) + path[1..]
                : "Dispositivo Desconocido";
        }
    }
}
