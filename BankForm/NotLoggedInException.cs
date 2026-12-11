using System;

namespace Project3
{
    internal sealed class NotLoggedInException : BankException
    {
        public NotLoggedInException(string message) : base(message) { }
    }
}
