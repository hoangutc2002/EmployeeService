using EmployeeService.Application.Services;

namespace EmployeeService.Api.Extensions
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<EmployeeService.Application.Services.EmployeeService>();
            services.AddScoped<DepartmentService>();
            return services;
        }
    }
}
