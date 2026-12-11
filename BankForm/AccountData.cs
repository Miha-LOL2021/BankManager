using System;

namespace BankManager
{
    // What is saved to the file for one account
    internal sealed class AccountData
    {
        public string OwnerUsername { get; set; }
        public Guid AccountNumber { get; set; }
        public decimal Balance { get; set; }

        // null for a regular account, the rate in percent for a savings account
        public decimal? InterestRateInPercent { get; set; }
    }
}
