using LiteDB;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace AutoKeyboardMacro.data
{
    public class LiteDbContext : IDisposable
    {
        public LiteDatabase Database { get; }

        public LiteDbContext()
        {
            var folder =
                Path.Combine(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData),
                    "AutoKeyboardMacro");

            Directory.CreateDirectory(folder);

            var dbPath =
                Path.Combine(folder, "AutoKeyboardMacro.db");
            Debug.WriteLine(dbPath);
            Database = new LiteDatabase(dbPath);
        }

        public void Dispose()
        {
            Database.Dispose();
        }
    }
}
