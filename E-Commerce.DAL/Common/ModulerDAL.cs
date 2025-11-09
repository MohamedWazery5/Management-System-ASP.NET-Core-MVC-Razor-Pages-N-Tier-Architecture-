
namespace E_Commerce.DAL.Common
{
    public static class ModulerDAL
    {
        public static IServiceCollection AddBusinessDAL(this IServiceCollection services)
        {
            services.AddScoped<IEmployeeRepo, EmployeeRepo>();
            services.AddScoped<IDepartmentRepo, DepartmentRepo>();

            return services;
        }
    }
}
