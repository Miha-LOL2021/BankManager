using System;

namespace Project3
{
    internal sealed class UserNotFoundException : Exception
    {
        public UserNotFoundException(string message) : base(message) { }
    }
}
