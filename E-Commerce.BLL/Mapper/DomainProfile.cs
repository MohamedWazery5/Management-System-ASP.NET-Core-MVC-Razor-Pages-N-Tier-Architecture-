
namespace E_Commerce.BLL.Mapper
{
    public class DomainProfile:Profile
    {
        public DomainProfile()
        {
            CreateMap<Employee, GetEmployeeVM>()
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Name));
            CreateMap<Employee, CreateEmployeeVM>().ReverseMap();
            CreateMap<Employee, UpdateEmployeeVM>().ReverseMap();
            CreateMap<Department, GetDepartmentVM>().ReverseMap();
            CreateMap<Department, CreateDepartmentVM>().ReverseMap();
            CreateMap<Department, UpdateDepartmentVM>().ReverseMap();
        }
    }
}
