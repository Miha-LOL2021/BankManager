using System;

namespace Project3
{
    internal sealed class UsernameTakenException : BankException
    {
        public UsernameTakenException(string message) : base(message) { }
    }
}
