using System;

namespace Project3
{
    internal sealed class LastAdminException : BankException
    {
        public LastAdminException(string message) : base(message) { }
    }
}
