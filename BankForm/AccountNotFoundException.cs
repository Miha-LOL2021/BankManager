using System;

namespace BankManager
{
    internal sealed class AccountNotFoundException : BankException
    {
        public AccountNotFoundException(string message) : base(message) { }
    }
}
