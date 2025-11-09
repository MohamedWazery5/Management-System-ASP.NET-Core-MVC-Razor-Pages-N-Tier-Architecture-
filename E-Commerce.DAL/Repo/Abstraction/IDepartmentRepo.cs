namespace E_Commerce.DAL.Repo.Abstraction
{
    public interface IDepartmentRepo
    {
        bool AddDepartment( Department department); 
        bool UpdateDepartment( Department department);
        bool DeleteDepartment( Department department);
        Department GetDepartment(int id);
        List<Department> GetAllDepartments();
    }
}
