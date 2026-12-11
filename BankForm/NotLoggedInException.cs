using System;

namespace Project3
{
    internal sealed class NotLoggedInException : Exception
    {
        public NotLoggedInException(string message) : base(message) { }
    }
}
