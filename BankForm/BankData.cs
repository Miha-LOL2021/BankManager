using System.Collections.Generic;

namespace BankManager
{
    // The whole file: the bank name, all users and all accounts
    internal sealed class BankData
    {
        public string Name { get; set; }
        public List<UserData> Users { get; set; } = new List<UserData>();
        public List<AccountData> Accounts { get; set; } = new List<AccountData>();
    }
}
