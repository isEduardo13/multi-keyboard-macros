using AutoKeyboardMacro.Models;
using LiteDB;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.repository
{
    public class KeyboardRepository : IKeyboardRepository
    {
        private readonly LiteDatabase _database;


        public KeyboardRepository(LiteDatabase database)
        {
            _database = database;
        }


        public void Delete(Guid id)
        {
            _database
           .GetCollection<KeyboardDevice>("keyboards")
           .Delete(id);
        }

        public Task<List<KeyboardDevice>> GetAllAsync()
        {

            var collection = _database.GetCollection<KeyboardDevice>("keyboards");
            return Task.FromResult(collection.FindAll().ToList());


        }

        public KeyboardDevice? GetByDeviceId(string deviceId)
        {
            return _database
           .GetCollection<KeyboardDevice>("keyboards")
           .FindOne(x => x.DeviceId == deviceId);
        }

        public Task SaveAsync(KeyboardDevice keyboard)
        {
            var collection = _database.GetCollection<KeyboardDevice>("keyboards");

          
            collection.Upsert(keyboard);

            return Task.CompletedTask;
        }
    }
}
