using AutoKeyboardMacro.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace AutoKeyboardMacro.Services
{


    public class MacroService : IMacroService
    {
        private readonly List<Macro> _macros = new();

        public void Execute(string deviceId, ushort keyCode)
        {
            var macro = _macros.FirstOrDefault(m =>
                m.DeviceId == deviceId &&
                m.KeyCode == keyCode);

            if (macro == null)
                return;

            ExecuteAction(macro);

        }

        public void ExecuteAction(Macro macro)
        {
            switch (macro.ActionType)
            {
                case MacroActionType.LaunchProgram:

                    Process.Start(new ProcessStartInfo
                    {
                        FileName = macro.Value,
                        UseShellExecute = true
                    });

                    break;
            }

        }

        public void RegisterMacro(Macro macro)
        {
            _macros.Add(macro);

        }

        public Macro getFirstMacro() {
            return _macros[0];
        }

    }
}
