using AutoKeyboardMacro.Models;
using AutoKeyboardMacro.repository;
using System;
using System.Collections.Generic;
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
                var persisted = saved.FirstOrDefault(k => k.DeviceId == hw.DeviceId);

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

         
            _detection.UpdateHandleCache(result);

            return result;
        }
    }
}
