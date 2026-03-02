namespace Devices.Domain.Exceptions;

public class DeviceNotFoundException : DomainException
{
    public DeviceNotFoundException(Guid id)
        : base($"Device with id '{id}' was not found.", 404)
    {
    }
}
