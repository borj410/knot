using System;

namespace KnotBackend.shared.Domain.Exceptions
{
    /// <summary>
    /// Exception thrown when an entity already exists based on uniqueness criteria.
    /// </summary>
    public class DuplicateEntityException : Exception
    {
        public DuplicateEntityException() { }

        public DuplicateEntityException(string message) : base(message) { }

        public DuplicateEntityException(string message, Exception innerException) : base(message, innerException) { }
    }
}