namespace BankManager
{
    // Read-only row for the accounts table. Holds no password data
    internal sealed class AccountInfo
    {
        public string Username { get; }
        public string FullName { get; }
        public string Type { get; }
        public decimal Balance { get; }
        public decimal InterestRate { get; }

        public AccountInfo(BankAccount account)
        {
            Username = account.Owner.Username;
            FullName = account.Owner.Name + " " + account.Owner.FamilyName;
            Balance = account.Balance;

            if (account is SavingsAccount savings)
            {
                Type = "Savings";
                InterestRate = savings.InterestRateInPercent;
            }
            else
            {
                Type = "Regular";
                InterestRate = 0;
            }
        }
    }
}
