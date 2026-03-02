using Devices.Application.Services;
using Devices.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Devices.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(Mapping.DeviceMappingProfile).Assembly);
        services.AddValidatorsFromAssemblyContaining<CreateDeviceRequestValidator>();
        services.AddScoped<IDeviceService, DeviceService>();
        return services;
    }
}
