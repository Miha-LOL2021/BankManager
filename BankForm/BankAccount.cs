using System;

namespace BankManager
{
    internal class BankAccount
    {
        private const int MAX_AMOUNT_FOR_DEPOSIT = 20000;

        public User Owner { get; }
        public Guid AccountNumber { get; }
        public decimal Balance { get; protected set; }

        public BankAccount(User owner)
        {
            if (owner == null)
                throw new ArgumentNullException(nameof(owner));

            Owner = owner;
            AccountNumber = Guid.NewGuid();
            Balance = 0;
        }

        public BankAccount(AccountData data, User owner)
        {
            if (data == null)
                throw new ArgumentNullException(nameof(data));

            if (data.Balance < 0)
                throw new ArgumentException(nameof(data.Balance) + " cannot be negative", nameof(data.Balance));

            if (owner == null)
                throw new ArgumentNullException(nameof(owner));

            if (data.AccountNumber == Guid.Empty)
                throw new ArgumentException(nameof(data.AccountNumber) + " cannot be empty", nameof(data.AccountNumber));

            Owner = owner;
            AccountNumber = data.AccountNumber;
            Balance = data.Balance;
        }

        public virtual AccountData ToData()
        {
            AccountData data = new AccountData
            {
                OwnerUsername = Owner.Username,
                AccountNumber = AccountNumber,
                Balance = Balance
            };

            return data;
        }

        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException(nameof(amount) + " must be positive", nameof(amount));

            if (amount > MAX_AMOUNT_FOR_DEPOSIT)
                throw new ArgumentException(nameof(amount) + " must be less or equal to $" + MAX_AMOUNT_FOR_DEPOSIT, nameof(amount));

            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException(nameof(amount) + " must be positive", nameof(amount));

            if (amount > Balance)
                throw new InvalidOperationException("You do not have enough money on your balance to achieve this operation");

            Balance -= amount;
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            BankAccount other = (BankAccount)obj;

            return AccountNumber.Equals(other.AccountNumber);
        }

        public override int GetHashCode()
        {
            return AccountNumber.GetHashCode();
        }

        public override string ToString()
        {
            return $"Owner:{Owner}, Account number:{AccountNumber}, Balance:${Balance}";
        }
    }
}
