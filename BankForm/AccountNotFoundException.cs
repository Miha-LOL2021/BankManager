using System;

namespace Project3
{
    internal sealed class AccountNotFoundException : BankException
    {
        public AccountNotFoundException(string message) : base(message) { }
    }
}
