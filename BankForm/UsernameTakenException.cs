using System;

namespace Project3
{
    internal sealed class UsernameTakenException : Exception
    {
        public UsernameTakenException(string message) : base(message) { }
    }
}
