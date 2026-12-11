using System;

namespace BankManager
{
    internal sealed class SavingsAccount: BankAccount
    {
        public decimal InterestRateInPercent { get; }

        public SavingsAccount(User owner, decimal interestRateInPercent) : base (owner)
        {
            InterestRateValidation(interestRateInPercent);

            InterestRateInPercent = interestRateInPercent;
        }

        public SavingsAccount(AccountData data, User owner) : base(data, owner)
        {
            if (!data.InterestRateInPercent.HasValue)
                throw new ArgumentException(nameof(data.InterestRateInPercent) + " cannot be empty", nameof(data.InterestRateInPercent));

            decimal interestRateInPercent = data.InterestRateInPercent.Value;

            InterestRateValidation(interestRateInPercent);

            InterestRateInPercent = interestRateInPercent;
        }

        private static void InterestRateValidation(decimal interestRateInPercent)
        {
            if (interestRateInPercent <= 0)
                throw new ArgumentException(nameof(interestRateInPercent) + " must be positive", nameof(interestRateInPercent));

            if (interestRateInPercent > 100)
                throw new ArgumentException(nameof(interestRateInPercent) + " must be less or equal to 100", nameof(interestRateInPercent));
        }

        public override AccountData ToData()
        {
            AccountData data = base.ToData();
            data.InterestRateInPercent = InterestRateInPercent;

            return data;
        }

        public override void Deposit(decimal amount)
        {
            base.Deposit(amount);

            Balance += Math.Round(amount * (InterestRateInPercent / 100), 2);
        }

        public override string ToString()
        {
            return base.ToString() + $", Interest rate:{InterestRateInPercent}%";
        }
    }
}
