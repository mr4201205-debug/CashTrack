namespace CashTrack.Core.Exceptions;

// Thrown when a business rule is broken (for example, a negative amount).
//if (...) throw new DomainException("...");
public class DomainException : Exception
{
	public DomainException(string message) : base(message) { }
}

