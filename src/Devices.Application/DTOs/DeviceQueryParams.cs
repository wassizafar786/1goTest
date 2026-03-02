using Devices.Domain;

namespace Devices.Application.DTOs;

public record DeviceQueryParams(
    string? Brand = null,
    DeviceState? State = null,
    int Page = 1,
    int PageSize = 20);
