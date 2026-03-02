using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Domain;
using Microsoft.EntityFrameworkCore;
using Devices.Infrastructure.Persistence;

namespace Devices.Infrastructure.Repositories;

public class DeviceRepository : IDeviceRepository
{
    private readonly DeviceDbContext _context;

    public DeviceRepository(DeviceDbContext context)
    {
        _context = context;
    }

    public async Task<Device?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Devices.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task<PagedResult<Device>> GetAllAsync(DeviceQueryParams query, CancellationToken cancellationToken = default)
    {
        var queryable = _context.Devices.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Brand))
            queryable = queryable.Where(d => d.Brand == query.Brand);

        if (query.State.HasValue)
            queryable = queryable.Where(d => d.State == query.State.Value);

        var totalCount = await queryable.CountAsync(cancellationToken);

        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);
        var items = await queryable
            .OrderBy(d => d.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Device>(items, totalCount, page, pageSize);
    }

    public async Task<Device> AddAsync(Device device, CancellationToken cancellationToken = default)
    {
        _context.Devices.Add(device);
        await _context.SaveChangesAsync(cancellationToken);
        return device;
    }

    public async Task UpdateAsync(Device device, CancellationToken cancellationToken = default)
    {
        _context.Devices.Update(device);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Device device, CancellationToken cancellationToken = default)
    {
        device.IsDeleted = true;
        _context.Devices.Update(device);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Devices.AnyAsync(d => d.Id == id && !d.IsDeleted, cancellationToken);
    }
}
