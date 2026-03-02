using System.Net;
using System.Net.Http.Json;
using Devices.Application.DTOs;
using Devices.Application.Services;
using Devices.Domain;
using Devices.Domain.Exceptions;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Moq;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Xunit;

namespace Devices.Tests.Integration;

public class DevicesApiTests
{
    private static readonly JsonSerializerSettings JsonSettings = new()
    {
        Converters = { new StringEnumConverter() },
        NullValueHandling = NullValueHandling.Ignore
    };

    private static async Task<T?> ReadAsAsync<T>(HttpContent content, CancellationToken ct = default)
    {
        var json = await content.ReadAsStringAsync(ct);
        return JsonConvert.DeserializeObject<T>(json, JsonSettings);
    }

    private static WebApplicationFactory<Program> CreateFactory(Mock<IDeviceService>? serviceMock = null)
    {
        var mock = serviceMock ?? new Mock<IDeviceService>();
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseSetting(WebHostDefaults.EnvironmentKey, "Testing");
                builder.ConfigureTestServices(services =>
                {
                    var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(IDeviceService));
                    if (descriptor != null)
                        services.Remove(descriptor);
                    services.AddSingleton(mock.Object);
                });
            });
    }

    [Fact]
    public async Task PostDevice_ReturnsCreatedAndGetReturnsDevice()
    {
        var deviceId = Guid.NewGuid();
        var createdDto = new DeviceDto(deviceId, "Laptop", "Acme", DeviceState.Available, DateTime.UtcNow, null, null, null, true, false);
        var serviceMock = new Mock<IDeviceService>();
        serviceMock
            .Setup(s => s.CreateAsync(It.IsAny<CreateDeviceRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdDto);
        serviceMock
            .Setup(s => s.GetByIdAsync(deviceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdDto);

        await using var factory = CreateFactory(serviceMock);
        var client = factory.CreateClient();

        var create = new CreateDeviceRequest("Laptop", "Acme", DeviceState.Available);
        var createResponse = await client.PostAsJsonAsync("/api/devices", create);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await ReadAsAsync<DeviceDto>(createResponse.Content);
        created.Should().NotBeNull();
        created!.Name.Should().Be("Laptop");
        created.Brand.Should().Be("Acme");
        created.State.Should().Be(DeviceState.Available);
        created.Id.Should().Be(deviceId);

        var getResponse = await client.GetAsync($"/api/devices/{created.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var fetched = await ReadAsAsync<DeviceDto>(getResponse.Content);
        fetched!.Id.Should().Be(created.Id);
        fetched.Name.Should().Be("Laptop");
    }

    [Fact]
    public async Task DeleteDevice_InUse_ReturnsConflict()
    {
        var deviceId = Guid.NewGuid();
        var serviceMock = new Mock<IDeviceService>();
        serviceMock
            .Setup(s => s.DeleteAsync(deviceId, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new DeviceInUseException("delete this device"));

        await using var factory = CreateFactory(serviceMock);
        var client = factory.CreateClient();

        var deleteResponse = await client.DeleteAsync($"/api/devices/{deviceId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task GetDevices_WithBrandFilter_ReturnsFiltered()
    {
        var filtered = new List<DeviceDto>
        {
            new(Guid.NewGuid(), "L1", "BrandA", DeviceState.Available, DateTime.UtcNow, null, null, null, true, false)
        };
        var serviceMock = new Mock<IDeviceService>();
        serviceMock
            .Setup(s => s.CreateAsync(It.IsAny<CreateDeviceRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((CreateDeviceRequest r, CancellationToken _) =>
                new DeviceDto(Guid.NewGuid(), r.Name, r.Brand, r.State, DateTime.UtcNow, null, null, null, true, false));
        serviceMock
            .Setup(s => s.GetAllAsync("BrandA", null, 1, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<DeviceDto>(filtered, 1, 1, 20));

        await using var factory = CreateFactory(serviceMock);
        var client = factory.CreateClient();

        await client.PostAsJsonAsync("/api/devices", new CreateDeviceRequest("L1", "BrandA", DeviceState.Available));
        await client.PostAsJsonAsync("/api/devices", new CreateDeviceRequest("L2", "BrandB", DeviceState.Available));

        var response = await client.GetAsync("/api/devices?brand=BrandA");
        response.EnsureSuccessStatusCode();
        var list = await ReadAsAsync<List<DeviceDto>>(response.Content);
        list.Should().NotBeNull();
        list!.Count.Should().Be(1);
        list[0].Brand.Should().Be("BrandA");
    }
}
