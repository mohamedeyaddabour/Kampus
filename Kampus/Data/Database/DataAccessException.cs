using System;

namespace Kampus
{
    // A database or validation problem with a message that is safe to show to the student.
    public class DataAccessException : Exception
    {
        public DataAccessException(string message) : base(message) { }

        public DataAccessException(string message, Exception inner) : base(message, inner) { }
    }
}
