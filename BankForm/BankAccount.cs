using System;

namespace Project3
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
