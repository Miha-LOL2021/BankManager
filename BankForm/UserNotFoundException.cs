using System;

namespace BankManager
{
    internal sealed class UserNotFoundException : BankException
    {
        public UserNotFoundException(string message) : base(message) { }
    }
}
