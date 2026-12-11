using System;

namespace Project3
{
    internal sealed class LastAdminException : Exception
    {
        public LastAdminException(string message) : base(message) { }
    }
}
