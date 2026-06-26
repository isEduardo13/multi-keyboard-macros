using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using WinRT.Interop;

namespace AutoKeyboardMacro.Interop
{
    public class RawInputKeyboardRouter
    {
        private const int WM_INPUT = 0x00FF;
        private const int RIDEV_INPUTSINK = 0x00000100;
        private const int RID_INPUT = 0x10000003;
        private const int WM_KEYDOWN = 0x0100;
        private const int GWLP_WNDPROC = -4;

        private nint _hwnd;
        private nint _oldWndProc;
        private WndProcDelegate ?_newWndProc;

        public event Action<nint, ushort>? KeyPressedFromDevice;

        #region Win32 structs
        [StructLayout(LayoutKind.Sequential)]
        public struct RAWKEYBOARD
        {
            public ushort MakeCode;
            public ushort Flags;
            public ushort Reserved;
            public ushort VKey;
            public uint Message;
            public uint ExtraInformation;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RAWINPUTDEVICE
        {
            public ushort usUsagePage;
            public ushort usUsage;
            public uint dwFlags;
            public nint hwndTarget;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RAWINPUTHEADER
        {
            public uint dwType;
            public uint dwSize;
            public nint hDevice;
            public nint wParam;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RAWINPUT
        {
            public RAWINPUTHEADER header;
            public RAWKEYBOARD keyboard;
        }



        #endregion

        #region Win32 imports

        [DllImport("user32.dll")]
        private static extern bool RegisterRawInputDevices(
            RAWINPUTDEVICE[] pRawInputDevices,
            uint uiNumDevices,
            uint cbSize);

        [DllImport("user32.dll")]
        private static extern uint GetRawInputData(
            nint hRawInput,
            uint uiCommand,
            nint pData,
            ref uint pcbSize,
            uint cbSizeHeader);

        [DllImport("user32.dll")]
        private static extern nint SetWindowLongPtr(
            nint hWnd,
            int nIndex,
            nint dwNewLong);

        [DllImport("user32.dll")]
        private static extern nint CallWindowProc(
            nint lpPrevWndFunc,
            nint hWnd,
            uint msg,
            nint wParam,
            nint lParam);



        #endregion

        private delegate nint WndProcDelegate(nint hWnd, uint msg, nint wParam, nint lParam);

        public void Attach(Window window)
        {
            _hwnd = WindowNative.GetWindowHandle(window);

            RegisterKeyboard();

            _newWndProc = WndProc;
            _oldWndProc = SetWindowLongPtr(
                _hwnd,
                GWLP_WNDPROC,
                Marshal.GetFunctionPointerForDelegate(_newWndProc));

        }

        private void RegisterKeyboard()
        {
            var rid = new RAWINPUTDEVICE[]
            {
                new RAWINPUTDEVICE
                {
                    usUsagePage = 0x01,
                    usUsage = 0x06, // keyboard
                    dwFlags = RIDEV_INPUTSINK,
                    hwndTarget = _hwnd
                }
            };

            RegisterRawInputDevices(rid, (uint)rid.Length, (uint)Marshal.SizeOf<RAWINPUTDEVICE>());
        }

        private nint WndProc(nint hWnd, uint msg, nint wParam, nint lParam)
        {
            if (msg == WM_INPUT)
            {
                ProcessRawInput(lParam);
            }

            return CallWindowProc(_oldWndProc, hWnd, msg, wParam, lParam);
        }

        private void ProcessRawInput(nint hRawInput)
        {
            uint size = 0;
            GetRawInputData(hRawInput, RID_INPUT, nint.Zero, ref size, (uint)Marshal.SizeOf<RAWINPUTHEADER>());

            if (size == 0) return;

            nint buffer = Marshal.AllocHGlobal((int)size);
            try
            {
                if (GetRawInputData(hRawInput, RID_INPUT, buffer, ref size, (uint)Marshal.SizeOf<RAWINPUTHEADER>()) == uint.MaxValue)
                    return;

                var header = Marshal.PtrToStructure<RAWINPUTHEADER>(buffer);
                const uint RIM_TYPEKEYBOARD = 1;

                if (header.dwType != RIM_TYPEKEYBOARD)
                    return;

                nint keyboardPtr = buffer + Marshal.SizeOf<RAWINPUTHEADER>();
                var keyboard = Marshal.PtrToStructure<RAWKEYBOARD>(keyboardPtr);

              
                const uint WM_SYSKEYDOWN = 0x0104;
                bool isKeyDown = keyboard.Message == WM_KEYDOWN || keyboard.Message == WM_SYSKEYDOWN;

              
                bool isKeyReleased = (keyboard.Flags & 1) == 1;

                if (isKeyDown && !isKeyReleased)
                {
                   
                    KeyPressedFromDevice?.Invoke(header.hDevice, keyboard.VKey);
                }
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }
    }
    }
