namespace E_Commerce.BLL.Common
{
    public static class ModulerBLL
    {
        public static IServiceCollection AddBusinessBLL(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddAutoMapper(x=>x.AddProfile(new DomainProfile()));
            services.AddScoped<IDepartmentService, DepartmentService>();

            return services;
        }
    }
}
