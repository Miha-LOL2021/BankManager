using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project3
{
    internal class SavingsAccount: BankAccount
    {
        [JsonInclude]
        public decimal interestRate { get; private set; }

        public SavingsAccount(string owner, decimal interestRate, string password) : base (owner, password)
        {
            this.interestRate = interestRate;
        }

        public override (string msg, string titleMsg)? deposit(decimal amount)
        {
            if (amount > 20000)
            {
                return ("Number can't be more than 20,000", "Deposit Failed");
            }

            balance += amount + amount*(interestRate / 100);
            return null;
        }
    }
}
