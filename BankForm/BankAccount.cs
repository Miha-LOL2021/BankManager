using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project3
{
    [JsonDerivedType(typeof(SavingsAccount), "savings")]

    public class BankAccount
    {

        [JsonInclude]
        public string owner { get; private set; }

        [JsonInclude]
        public Guid accountNumber { get; private set; }

        [JsonInclude]
        public decimal balance { get; protected set; }

        [JsonInclude]
        public string password { get; protected set; }

        [JsonInclude]
        protected string noCensorshipPassword;

        public BankAccount()
        {

        }
        public BankAccount(string ownerName, string password)
        {
            this.owner = ownerName;
            noCensorshipPassword = password;
            accountNumber = Guid.NewGuid();
            balance = 0;
            this.password = "********";
        }

        public virtual (string msg, string titleMsg)? deposit(decimal amount)
        {
            if (amount > 20000)
            {
                return ("Number can't be more than 20,000", "Deposit Failed");
            }

            balance += amount;
            return null;
        }

        public (string msg, string titleMsg)? withdraw(decimal amount)
        {
            if (amount < 0)
            {
                return ("Number can't be negative", "Withdraw Failed");
            }
            if (balance - amount >= 0)
            {
                balance -= amount;
            }
            else
            {
                return ("The amount of money in your account less than what you are trying to withdraw.", "Withdraw Failed");
            }

            return null;
        }

        public (string msg, string titleMsg)? passwordCheck(string password)
        {
            if (password == noCensorshipPassword)
            {
                return ($"Login as {owner} complete", "Login Successfully");
            }
            else
            {
                return ("Wrong password. Try again", "Login Failed");
            }
        }

        public void showPassword()
        {
            password = noCensorshipPassword;
        }

        public void unShowPassword()
        {
            password = "********";
        }
    }
}
