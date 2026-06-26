using AutoKeyboardMacro.Models;
using LiteDB;
using System;
using System.Collections.Generic;
using System.Text;

namespace AutoKeyboardMacro.data
{
    public class DatabaseInitializer
    {
        private readonly LiteDatabase _database;

        public DatabaseInitializer(LiteDatabase database)
        {
            _database = database;
        }

        public void Initialize()
        {
            var collection = _database.GetCollection<KeyboardDevice>("keyboards");

            collection.EnsureIndex(x => x.DeviceId);
        }
    }
}
