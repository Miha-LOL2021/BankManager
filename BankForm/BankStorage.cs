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

            // Write to a temporary file first and swap it in only when it's complete.
            // If the app crashes in the middle of writing, the old file stays whole
            string tempFile = DataFile + ".tmp";

            File.WriteAllText(tempFile, json);

            if (File.Exists(DataFile))
                File.Replace(tempFile, DataFile, null);
            else
                File.Move(tempFile, DataFile);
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
