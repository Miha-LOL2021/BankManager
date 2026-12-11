using System.Text.Json.Serialization;

namespace BankManager
{
    // What is saved to the file for one user. The password itself is never saved, only the salt and the hash
    internal sealed class UserData
    {
        public string Name { get; set; }
        public string FamilyName { get; set; }
        public string Username { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Role Role { get; set; }

        public string Salt { get; set; }
        public string PasswordHash { get; set; }
    }
}
