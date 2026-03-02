using AutoMapper;
using Devices.Application.DTOs;
using Devices.Application.Interfaces;
using Devices.Application.Mapping;
using Devices.Application.Services;
using Devices.Domain;
using Devices.Domain.Exceptions;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Devices.Tests.Unit;

public class DeviceServiceTests
{
    private readonly Mock<IDeviceRepository> _repositoryMock;
    private readonly IMapper _mapper;
    private readonly Mock<ILogger<DeviceService>> _loggerMock;
    private readonly DeviceService _sut;

    public DeviceServiceTests()
    {
        _repositoryMock = new Mock<IDeviceRepository>();
        var config = new MapperConfiguration(cfg => cfg.AddProfile<DeviceMappingProfile>());
        _mapper = config.CreateMapper();
        _loggerMock = new Mock<ILogger<DeviceService>>();
        _sut = new DeviceService(_repositoryMock.Object, _mapper, _loggerMock.Object);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsDeviceDto()
    {
        var request = new CreateDeviceRequest("Laptop", "Acme", DeviceState.Available);
        Device? captured = null;
        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Device>(), It.IsAny<CancellationToken>()))
            .Callback<Device, CancellationToken>((d, _) => captured = d)
            .ReturnsAsync((Device d, CancellationToken _) => d);

        var result = await _sut.CreateAsync(request);

        result.Should().NotBeNull();
        result.Name.Should().Be("Laptop");
        result.Brand.Should().Be("Acme");
        result.State.Should().Be(DeviceState.Available);
        result.Id.Should().NotBeEmpty();
        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        captured!.Name.Should().Be("Laptop");
        captured.Brand.Should().Be("Acme");
    }

    [Fact]
    public async Task UpdateAsync_DeviceNotInUse_UpdatesSuccessfully()
    {
        var id = Guid.NewGuid();
        var device = new Device
        {
            Id = id,
            Name = "Old",
            Brand = "OldBrand",
            State = DeviceState.Available,
            CreatedAt = DateTime.UtcNow.AddDays(-1),
            IsActive = true,
            IsDeleted = false
        };
        var request = new UpdateDeviceRequest("New", "NewBrand", DeviceState.Inactive);
        _repositoryMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(device);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Device>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var result = await _sut.UpdateAsync(id, request);

        result.Should().NotBeNull();
        result!.Name.Should().Be("New");
        result.Brand.Should().Be("NewBrand");
        result.State.Should().Be(DeviceState.Inactive);
    }

    [Fact]
    public async Task UpdateAsync_DeviceNotFound_ThrowsDeviceNotFoundException()
    {
        var id = Guid.NewGuid();
        _repositoryMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync((Device?)null);

        var act = () => _sut.UpdateAsync(id, new UpdateDeviceRequest("New", "NewBrand", DeviceState.Available));

        await act.Should().ThrowAsync<DeviceNotFoundException>();
    }

    [Fact]
    public async Task UpdateAsync_DeviceInUse_ThrowsInvalidUpdateException()
    {
        var id = Guid.NewGuid();
        var device = new Device
        {
            Id = id,
            Name = "Laptop",
            Brand = "Acme",
            State = DeviceState.InUse,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            IsDeleted = false
        };
        var request = new UpdateDeviceRequest("NewName", "NewBrand", DeviceState.InUse);
        _repositoryMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(device);

        var act = () => _sut.UpdateAsync(id, request);

        await act.Should().ThrowAsync<InvalidUpdateException>()
            .WithMessage("*Name and Brand cannot be updated while the device is in use*");
    }

    [Fact]
    public async Task DeleteAsync_DeviceInUse_ThrowsDeviceInUseException()
    {
        var id = Guid.NewGuid();
        var device = new Device
        {
            Id = id,
            Name = "Laptop",
            Brand = "Acme",
            State = DeviceState.InUse,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            IsDeleted = false
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(device);

        var act = () => _sut.DeleteAsync(id);

        await act.Should().ThrowAsync<DeviceInUseException>()
            .WithMessage("*delete*");
    }

    [Fact]
    public async Task DeleteAsync_DeviceAvailable_DeletesSuccessfully()
    {
        var id = Guid.NewGuid();
        var device = new Device
        {
            Id = id,
            Name = "Laptop",
            Brand = "Acme",
            State = DeviceState.Available,
            CreatedAt = DateTime.UtcNow,
            IsActive = true,
            IsDeleted = false
        };
        _repositoryMock.Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(device);
        _repositoryMock.Setup(r => r.DeleteAsync(It.IsAny<Device>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);

        var result = await _sut.DeleteAsync(id);

        result.Should().BeTrue();
    }

    [Fact]
    public async Task GetAllAsync_WithBrandFilter_ReturnsFilteredResults()
    {
        var devices = new List<Device>
        {
            new() { Id = Guid.NewGuid(), Name = "L1", Brand = "Acme", State = DeviceState.Available, CreatedAt = DateTime.UtcNow, IsActive = true, IsDeleted = false }
        };
        var paged = new PagedResult<Device>(devices, 1, 1, 10);
        _repositoryMock.Setup(r => r.GetAllAsync(It.Is<DeviceQueryParams>(q => q.Brand == "Acme" && q.Page == 1 && q.PageSize == 10), It.IsAny<CancellationToken>())).ReturnsAsync(paged);

        var result = await _sut.GetAllAsync("Acme", null, 1, 10);

        result.Items.Should().HaveCount(1);
        result.Items[0].Brand.Should().Be("Acme");
        result.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task GetAllAsync_WithStateFilter_ReturnsFilteredResults()
    {
        var devices = new List<Device>
        {
            new() { Id = Guid.NewGuid(), Name = "L1", Brand = "Acme", State = DeviceState.InUse, CreatedAt = DateTime.UtcNow, IsActive = true, IsDeleted = false }
        };
        var paged = new PagedResult<Device>(devices, 1, 1, 10);
        _repositoryMock.Setup(r => r.GetAllAsync(It.Is<DeviceQueryParams>(q => q.State == DeviceState.InUse && q.Page == 1 && q.PageSize == 10), It.IsAny<CancellationToken>())).ReturnsAsync(paged);

        var result = await _sut.GetAllAsync(null, DeviceState.InUse, 1, 10);

        result.Items.Should().HaveCount(1);
        result.Items[0].State.Should().Be(DeviceState.InUse);
    }
}
