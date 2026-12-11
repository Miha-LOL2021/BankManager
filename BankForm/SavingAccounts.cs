using System;

namespace Project3
{
    internal sealed class SavingsAccount: BankAccount
    {
        public decimal InterestRate { get; }

        public SavingsAccount(User owner, decimal interestRateInPercent) : base (owner)
        {
            if (interestRateInPercent <= 0)
                throw new ArgumentException(nameof(interestRateInPercent) + " must be positive", nameof(interestRateInPercent));

            if (interestRateInPercent > 100)
                throw new ArgumentException(nameof(interestRateInPercent) + " must be less or equal to 100", nameof(interestRateInPercent));

            InterestRate = interestRateInPercent;
        }

        public override void Deposit(decimal amount)
        {
            base.Deposit(amount);

            Balance += Math.Round(amount * (InterestRate / 100), 2);
        }

        public override string ToString()
        {
            return base.ToString() + $", Interest rate:{InterestRate}%";
        }
    }
}
