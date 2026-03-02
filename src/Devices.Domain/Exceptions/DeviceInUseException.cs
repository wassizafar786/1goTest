namespace Devices.Domain.Exceptions;

public class DeviceInUseException : DomainException
{
    public DeviceInUseException(string action)
        : base($"Cannot {action} because the device is currently in use.", 409)
    {
    }
}
