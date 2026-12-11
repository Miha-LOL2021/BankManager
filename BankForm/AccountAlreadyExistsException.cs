using System;

namespace BankManager
{
    internal sealed class AccountAlreadyExistsException : BankException
    {
        public AccountAlreadyExistsException(string message) : base(message) { }
    }
}
