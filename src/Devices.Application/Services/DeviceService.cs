using AutoMapper;
using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Domain;
using Devices.Domain.Exceptions;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.Extensions.Logging;

namespace Devices.Application.Services;

public class DeviceService : IDeviceService
{
    private readonly IDeviceRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<DeviceService> _logger;

    public DeviceService(
        IDeviceRepository repository,
        IMapper mapper,
        ILogger<DeviceService> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<DeviceDto> CreateAsync(CreateDeviceRequest request, CancellationToken cancellationToken = default)
    {
        var device = _mapper.Map<Device>(request);
        device.Id = Guid.NewGuid();
        device.CreatedBy = null;
        device.CreatedAt = DateTime.UtcNow;
        device.UpdatedAt = null;
        device.UpdatedBy = null;
        device.IsActive = true;
        device.IsDeleted = false;

        var created = await _repository.AddAsync(device, cancellationToken);
        _logger.LogInformation("Created device {DeviceId}", created.Id);
        return _mapper.Map<DeviceDto>(created);
    }

    public async Task<DeviceDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var device = await _repository.GetByIdAsync(id, cancellationToken);
        return device == null ? null : _mapper.Map<DeviceDto>(device);
    }

    public async Task<PagedResult<DeviceDto>> GetAllAsync(string? brand, DeviceState? state, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var pageNumber = Math.Max(1, page);
        var size = Math.Clamp(pageSize, 1, 100);
        var query = new DeviceQueryParams(
            Brand: string.IsNullOrWhiteSpace(brand) ? null : brand.Trim(),
            State: state,
            Page: pageNumber,
            PageSize: size);

        var result = await _repository.GetAllAsync(query, cancellationToken);
        var dtos = _mapper.Map<IReadOnlyList<DeviceDto>>(result.Items);
        return new PagedResult<DeviceDto>(dtos, result.TotalCount, result.Page, result.PageSize);
    }

    public async Task<DeviceDto?> UpdateAsync(Guid id, UpdateDeviceRequest request, CancellationToken cancellationToken = default)
    {
        var device = await _repository.GetByIdAsync(id, cancellationToken);
        if (device == null)
            throw new DeviceNotFoundException(id);

        if (device.State == DeviceState.InUse)
            throw new InvalidUpdateException("Name and Brand cannot be updated while the device is in use.");

        device.Name = request.Name;
        device.Brand = request.Brand;
        device.State = request.State;
        device.UpdatedAt = DateTime.UtcNow;
        device.UpdatedBy = null;

        await _repository.UpdateAsync(device, cancellationToken);
        _logger.LogInformation("Updated device {DeviceId}", id);
        return _mapper.Map<DeviceDto>(device);
    }

    public async Task<DeviceDto?> PatchAsync(Guid id, JsonPatchDocument<UpdateDeviceRequest> patch, CancellationToken cancellationToken = default)
    {
        var device = await _repository.GetByIdAsync(id, cancellationToken);
        if (device == null)
            throw new DeviceNotFoundException(id);

        var request = new UpdateDeviceRequest(device.Name, device.Brand, device.State);
        patch.ApplyTo(request);

        if (device.State == DeviceState.InUse)
        {
            if (request.Name != device.Name || request.Brand != device.Brand)
                throw new InvalidUpdateException("Name and Brand cannot be updated while the device is in use.");
        }

        device.Name = request.Name;
        device.Brand = request.Brand;
        device.State = request.State;
        device.UpdatedAt = DateTime.UtcNow;
        device.UpdatedBy = null;

        await _repository.UpdateAsync(device, cancellationToken);
        _logger.LogInformation("Patched device {DeviceId}", id);
        return _mapper.Map<DeviceDto>(device);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var device = await _repository.GetByIdAsync(id, cancellationToken);
        if (device == null)
            throw new DeviceNotFoundException(id);

        if (device.State == DeviceState.InUse)
            throw new DeviceInUseException("delete");

        device.UpdatedAt = DateTime.UtcNow;
        device.UpdatedBy = null;
        await _repository.DeleteAsync(device, cancellationToken);
        _logger.LogInformation("Deleted device {DeviceId}", id);
        return true;
    }
}
