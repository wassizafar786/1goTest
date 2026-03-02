using Devices.Domain;
using Devices.Application.DTOs;

namespace Devices.Application.Interfaces;

public interface IDeviceRepository
{
    Task<Device?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<Device>> GetAllAsync(DeviceQueryParams query, CancellationToken cancellationToken = default);
    Task<Device> AddAsync(Device device, CancellationToken cancellationToken = default);
    Task UpdateAsync(Device device, CancellationToken cancellationToken = default);
    Task DeleteAsync(Device device, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
