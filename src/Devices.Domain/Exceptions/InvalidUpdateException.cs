namespace Devices.Domain.Exceptions;

public class InvalidUpdateException : DomainException
{
    public InvalidUpdateException(string message)
        : base(message, 409)
    {
    }
}
