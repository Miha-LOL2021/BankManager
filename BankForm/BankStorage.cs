using System;
using System.IO;
using System.Text.Json;

namespace BankManager
{
    internal static class BankStorage
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { WriteIndented = true };

        // Next to the exe, so it does not depend on the folder the app was started from
        public static readonly string DataFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "accounts.json");

        public static void Save(BankData data)
        {
            string json = JsonSerializer.Serialize(data, Options);

            File.WriteAllText(DataFile, json);
        }

        public static BankData Load()
        {
            if (!File.Exists(DataFile))
                return null;

            string json = File.ReadAllText(DataFile);
            return JsonSerializer.Deserialize<BankData>(json);
        }
    }
}
