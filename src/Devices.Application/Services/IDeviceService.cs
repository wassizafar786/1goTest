using Devices.Application.DTOs;
using Devices.Domain;
using Microsoft.AspNetCore.JsonPatch;

namespace Devices.Application.Services;

public interface IDeviceService
{
    Task<DeviceDto> CreateAsync(CreateDeviceRequest request, CancellationToken cancellationToken = default);
    Task<DeviceDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<DeviceDto>> GetAllAsync(string? brand, DeviceState? state, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<DeviceDto?> UpdateAsync(Guid id, UpdateDeviceRequest request, CancellationToken cancellationToken = default);
    Task<DeviceDto?> PatchAsync(Guid id, JsonPatchDocument<UpdateDeviceRequest> patch, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
