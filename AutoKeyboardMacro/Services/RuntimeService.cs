using AutoKeyboardMacro.Interop;
using AutoKeyboardMacro.Models;
using AutoKeyboardMacro.repository;
using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Windows.System;

namespace AutoKeyboardMacro.Services
{
    public class RuntimeService
    {
        private readonly RawInputKeyboardRouter _router;
        private readonly IHotkeyService _hotkeyService;
        private readonly IKeyboardDetectionService _keyboardDetectionService;
        public event Action<nint, ushort, string, KeyboardDevice?>? OnKeyPressed;
        public List<KeyboardDevice> RegisteredKeyboards { get; } = new();

        public RuntimeService(
            RawInputKeyboardRouter router,
            IHotkeyService hotkeyService,
            IKeyboardDetectionService keyboardDetectionService,
            IKeyboardRepository keyboardRepository)
        {
            _router = router;
            _hotkeyService = hotkeyService;
            _keyboardDetectionService = keyboardDetectionService;

        }

        public void Start()
        {
            _router.KeyPressedFromDevice += OnRouterKeyPressed;
        }
        public void Stop()
        {
            _router.KeyPressedFromDevice -= OnRouterKeyPressed;
        }
        private void OnRouterKeyPressed(nint hDevice, ushort vKey)
        {   
            
            var keyboardInfo = _keyboardDetectionService.GetKeyboardByHandle(hDevice);
            string keyName = ((VirtualKey)vKey).ToString();

            Debug.WriteLine($"[Runtime] Tecla detectada: {keyName} | Teclado: {keyboardInfo?.DeviceHandle.ToString() ?? "Desconocido"}");

            
            OnKeyPressed?.Invoke(hDevice, vKey, keyName, keyboardInfo);

            
            //if (keyboardInfo != null)
            //    _hotkeyService.TryExecute(keyboardInfo.DeviceId, vKey);
        }
    }

    }

