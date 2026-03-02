using Devices.Domain;

namespace Devices.Application.DTOs;

public record UpdateDeviceRequest(string Name, string Brand, DeviceState State);
