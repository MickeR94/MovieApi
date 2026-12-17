using System;
using System.Collections.Generic;
using System.Text;

namespace MovieCore.Exceptions
{
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message)
        {

        }
    }
}
