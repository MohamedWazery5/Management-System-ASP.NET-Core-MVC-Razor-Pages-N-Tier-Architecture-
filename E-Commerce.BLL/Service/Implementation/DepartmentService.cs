namespace E_Commerce.BLL.Service.Implementation
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepo departmentRepo;
        private readonly IMapper mapper;

        public DepartmentService(IDepartmentRepo departmentRepo, IMapper mapper)
        {
            this.departmentRepo = departmentRepo;
            this.mapper = mapper;
        }

        public Response<List<GetDepartmentVM>> GetAllDepartments()
        {
            try
            {
                var result = departmentRepo.GetAllDepartments();

                var mappedResult = mapper.Map<List<GetDepartmentVM>>(result);

                return new Response<List<GetDepartmentVM>>(mappedResult, null, false);
            }
            catch (Exception ex)
            {
                return new Response<List<GetDepartmentVM>>(null, ex.Message, true);
            }
        }

        public Response<GetDepartmentVM> GetDepartmentById(int id)
        {
            try
            {
                var result = departmentRepo.GetDepartment(id);
                if (result == null)
                    return new Response<GetDepartmentVM>(null, "Department not found", true);

                var mappedResult = mapper.Map<GetDepartmentVM>(result);

                return new Response<GetDepartmentVM>(mappedResult, null, false);
            }
            catch (Exception ex)
            {
                return new Response<GetDepartmentVM>(null, ex.Message, true);
            }
        }

        public Response<bool> AddDepartment(CreateDepartmentVM model)
        {
            try
            {
                var department = mapper.Map<Department>(model);

                var success = departmentRepo.AddDepartment(department);

                return new Response<bool>(success, success ? null : "Failed to add department", !success);
            }
            catch (Exception ex)
            {
                return new Response<bool>(false, ex.Message, true);
            }
        }

        public Response<bool> UpdateDepartment(UpdateDepartmentVM model)
        {
            try
            {
                var department = mapper.Map<Department>(model);

                var success = departmentRepo.UpdateDepartment(department);

                return new Response<bool>(success, success ? null : "Failed to update department", !success);
            }
            catch (Exception ex)
            {
                return new Response<bool>(false, ex.Message, true);
            }
        }

        public Response<bool> DeleteDepartment(int id)
        {
            try
            {
                var department = departmentRepo.GetDepartment(id);
                if (department == null)
                    return new Response<bool>(false, "Department not found", true);

                var success = departmentRepo.DeleteDepartment(department);

                return new Response<bool>(success, success ? null : "Failed to delete department", !success);
            }
            catch (Exception ex)
            {
                return new Response<bool>(false, ex.Message, true);
            }
        }
    }
}
