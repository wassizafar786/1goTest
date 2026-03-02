using Devices.Domain;

namespace Devices.Application.DTOs;

public record DeviceDto(
    Guid Id,
    string Name,
    string Brand,
    DeviceState State,
    DateTime CreatedAt,
    string? CreatedBy,
    DateTime? UpdatedAt,
    string? UpdatedBy,
    bool IsActive,
    bool IsDeleted);
