using System;

namespace Project3
{
    internal sealed class AccountAlreadyExistsException : Exception
    {
        public AccountAlreadyExistsException(string message) : base(message) { }
    }
}
