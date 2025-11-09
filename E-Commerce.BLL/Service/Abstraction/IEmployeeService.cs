
namespace E_Commerce.BLL.Service.Abstraction
{
    public interface IEmployeeService
    {
        Response<List<GetEmployeeVM>> GetActiveEmployees();
        Response<List<GetEmployeeVM>> GetNotActiveEmployees();
        Response<GetEmployeeVM> GetEmployeeById(int id);

        Response<bool> AddEmployee(CreateEmployeeVM model);
        Response<bool> UpdateEmployee(UpdateEmployeeVM model);
        Response<bool> DeleteEmployee(int id, string deletedBy);
    }
}
