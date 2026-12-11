using System;

namespace Project3
{
    internal sealed class PermissionDeniedException : Exception
    {
        public PermissionDeniedException(string message) : base(message) { }
    }
}
