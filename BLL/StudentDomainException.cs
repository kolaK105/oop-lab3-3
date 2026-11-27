using System;

namespace BLL
{
    public class StudentDomainException : Exception
    {
        public StudentDomainException(string message) : base(message) { }
    }
}