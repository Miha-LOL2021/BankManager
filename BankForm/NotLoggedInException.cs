using System;

namespace BankManager
{
    internal sealed class NotLoggedInException : BankException
    {
        public NotLoggedInException(string message) : base(message) { }
    }
}
