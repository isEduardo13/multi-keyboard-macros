using AutoKeyboardMacro.Models;
using AutoKeyboardMacro.repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace AutoKeyboardMacro.Services
{


    public class HotkeyService : IHotkeyService
    {
        private readonly Dictionary<(string deviceId, ushort keyCode), HotkeyBinding> _bindings = new();
       
        private readonly IKeyboardRepository _repository;

        public HotkeyService(IKeyboardRepository repository)
        {
            _repository = repository;
            
        }

        public void Execute(string deviceId, ushort keyCode)
        {
            Debug.WriteLine("Ejecutando macro");
            if (!_bindings.TryGetValue((deviceId, keyCode), out var binding))
                return;

            ExecuteAction(binding);
        }

        private void ExecuteAction(HotkeyBinding binding)
        {
            if (binding.ActionType == MacroActionType.LaunchProgram)
            {
                Debug.WriteLine("Lanzando programa");
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = binding.Value,
                    UseShellExecute = true
                });
            }
        }

        public void Register(HotkeyBinding binding)
        {
            Debug.WriteLine("Macro registrada");
            _bindings[(binding.DeviceId, binding.KeyCode)] = binding;
        }
    }
}
