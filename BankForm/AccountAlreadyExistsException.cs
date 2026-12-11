using System;

namespace Project3
{
    internal sealed class AccountAlreadyExistsException : BankException
    {
        public AccountAlreadyExistsException(string message) : base(message) { }
    }
}
