namespace E_Commerce.BLL.Service.Abstraction
{
    public interface IDepartmentService
    {
        Response<List<GetDepartmentVM>> GetAllDepartments();
        Response<GetDepartmentVM> GetDepartmentById(int id);
        Response<bool> AddDepartment(CreateDepartmentVM model);
        Response<bool> UpdateDepartment(UpdateDepartmentVM model);
        Response<bool> DeleteDepartment(int id);
    }
}
