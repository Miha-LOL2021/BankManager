using System;

namespace Project3
{
    internal sealed class UserNotFoundException : BankException
    {
        public UserNotFoundException(string message) : base(message) { }
    }
}
