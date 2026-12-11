using System;

namespace BankManager
{
    // Base class for all bank errors, so the form can catch them in one place
    internal class BankException : Exception
    {
        public BankException(string message) : base(message) { }
    }
}
