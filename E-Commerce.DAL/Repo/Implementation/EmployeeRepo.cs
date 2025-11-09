
namespace E_Commerce.DAL.Repo.Implementation
{
    public class EmployeeRepo : IEmployeeRepo
    {
        private readonly E_CommerceDbContext Db;
        public EmployeeRepo(E_CommerceDbContext Db)
        {
            this.Db = Db;
        }

        public bool AddEmployee(Employee employee)
        {
            try
            {
                var result = Db.Employees.Add(employee);
                Db.SaveChanges();
                if (result.Entity.Id > 0)
                {
                    return true;
                }
                return false;

            }
            catch (Exception)
            {

                throw;
            }
        }

        public bool DeleteEmployee(Employee employee)
        {
            throw new NotImplementedException();
        }

        public List<Employee> GetAllEmployees(Expression<Func<Employee, bool>> Filter = null)
        {
            try
            {
                IQueryable<Employee> query = Db.Employees
                    .Include(e => e.Department); 

                if (Filter != null)
                {
                    query = query.Where(Filter);
                }

                return query.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public Employee GetEmployeeById(int id)
        {
            try
            {
                return Db.Employees
                         .Include(e => e.Department) 
                         .FirstOrDefault(e => e.Id == id);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public bool UpdateEmployee(Employee newEmployee)
        {
            try
            {
                var oldEmployee = Db.Employees.Where(e => e.Id== newEmployee.Id).FirstOrDefault();
                Db.SaveChanges();
                if (oldEmployee != null)
                {
                    var result =oldEmployee.Update(newEmployee.Name, newEmployee.Salary, "Wazery");
                    if (result)
                    {
                        Db.SaveChanges();
                        return true;
                    }
                    return false;
                }
                return false;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public Employee ToggleStatus(int id)
        {
            try
            {
                var employee = Db.Employees.Where(e => e.Id == id).FirstOrDefault();
                if (employee != null)
                {
                    var result = employee.ToggleStatus("Wazery");
                    if (result)
                    {
                        Db.SaveChanges();
                        return employee;
                    }
                    return employee;
                }
                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
