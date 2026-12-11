using System;

namespace BankManager
{
    internal sealed class UsernameTakenException : BankException
    {
        public UsernameTakenException(string message) : base(message) { }
    }
}
