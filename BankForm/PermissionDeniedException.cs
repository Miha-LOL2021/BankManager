using System;

namespace Project3
{
    internal sealed class PermissionDeniedException : BankException
    {
        public PermissionDeniedException(string message) : base(message) { }
    }
}
