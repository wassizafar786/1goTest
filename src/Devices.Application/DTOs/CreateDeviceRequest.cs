using Devices.Domain;

namespace Devices.Application.DTOs;

public record CreateDeviceRequest(string Name, string Brand, DeviceState State);
