
namespace E_Commerce.DAL.Repo.Abstraction
{
    public interface IEmployeeRepo
    {
        bool AddEmployee( Employee employee); 
        bool UpdateEmployee( Employee employee);
        bool DeleteEmployee( Employee employee);

        Employee GetEmployeeById(int id);
        List<Employee> GetAllEmployees(Expression<Func<Employee,bool>> Filter =null);
        Employee ToggleStatus(int id);



    }
}
