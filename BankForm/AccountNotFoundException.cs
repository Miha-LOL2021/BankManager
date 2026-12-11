using System;

namespace Project3
{
    internal sealed class AccountNotFoundException : Exception
    {
        public AccountNotFoundException(string message) : base(message) { }
    }
}
