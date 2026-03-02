namespace Devices.Domain;

public class Device : BaseEntity
{
    public required string Name { get; set; }
    public required string Brand { get; set; }
    public DeviceState State { get; set; }
}
