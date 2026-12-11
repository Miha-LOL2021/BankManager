using System;

namespace BankManager
{
    internal sealed class LastAdminException : BankException
    {
        public LastAdminException(string message) : base(message) { }
    }
}
