using System;

namespace BankManager
{
    internal sealed class PermissionDeniedException : BankException
    {
        public PermissionDeniedException(string message) : base(message) { }
    }
}
