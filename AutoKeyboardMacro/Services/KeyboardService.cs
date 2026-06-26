using AutoKeyboardMacro.Models;
using AutoKeyboardMacro.repository;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace AutoKeyboardMacro.Services
{
    public class KeyboardService
    {
        private readonly IKeyboardDetectionService _detection;
        private readonly IKeyboardRepository _repository;

        public KeyboardService(
            IKeyboardDetectionService detection,
            IKeyboardRepository repository)
        {
            _detection = detection;
            _repository = repository;
        }

      
        public async Task<List<KeyboardDevice>> SyncAsync()
        {
            var hardware = _detection.GetConnectedKeyboards();
            var saved = await _repository.GetAllAsync();
            var result = new List<KeyboardDevice>();

            foreach (var hw in hardware)
            {
                
                var persisted = saved.FirstOrDefault(k => k.Vid == hw.Vid && k.Pid == hw.Pid);

                if (persisted != null)
                {
                    persisted.DeviceHandle = hw.DeviceHandle;
                    result.Add(persisted);
                }
                else
                {
                    result.Add(hw);
                }
            }


            _detection.RebuildHandleCache(result);

            return result;
        }

        public async Task<KeyboardDevice> RegisterIfNewAsync(KeyboardDevice keyboard)
        {
            var saved = await _repository.GetAllAsync();
            var existing = saved.FirstOrDefault(k => k.Vid == keyboard.Vid && k.Pid == keyboard.Pid);
            if (existing != null)
            {
               
                existing.DeviceHandle = keyboard.   DeviceHandle;
                _detection.AddToHandleCache(existing);
                Debug.WriteLine($"[KeyboardManager] Ya registrado: {existing.Name}, handle actualizado.");
                return existing;
            }

            keyboard.Id = Guid.NewGuid();
            await _repository.SaveAsync(keyboard);
            _detection.AddToHandleCache(keyboard);
            Debug.WriteLine($"[KeyboardManager] Registrado nuevo: {keyboard.Name}");
            return keyboard;

        }

        public async Task<IReadOnlyList<KeyboardDevice>> GetAllAsync()
        {
            var saved = await _repository.GetAllAsync();

            // Enriquecer con handles frescos del cache
            foreach (var kb in saved)
            {
                var cached = _detection.GetKeyboardByVidPid(kb.Vid, kb.Pid);
                if (cached != null)
                    kb.DeviceHandle = cached.DeviceHandle;
            }

            return saved;
        }
    }
}
