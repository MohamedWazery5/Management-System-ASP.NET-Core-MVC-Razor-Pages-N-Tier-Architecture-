
namespace E_Commerce.DAL.Repo.Implementation
{
    public class DepartmentRepo : IDepartmentRepo
    {
        private readonly E_CommerceDbContext Db;

        public DepartmentRepo(E_CommerceDbContext Db)
        {
            this.Db = Db;
        }

        public bool AddDepartment(Department department)
        {
            try
            {
                Db.Departments.Add(department);
                Db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool UpdateDepartment(Department department)
        {
            try
            {
                var existing = Db.Departments.FirstOrDefault(x => x.Id == department.Id);
                if (existing == null)
                    return false;

                // Update values manually or via EF Core tracking
                Db.Entry(existing).CurrentValues.SetValues(department);
                Db.SaveChanges();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DeleteDepartment(Department department)
        {
            try
            {
                var existing = Db.Departments.FirstOrDefault(x => x.Id == department.Id);
                if (existing == null)
                    return false;

                Db.Departments.Remove(existing);
                Db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public List<Department> GetAllDepartments()
        {
            try
            {
                return Db.Departments.ToList();
            }
            catch (Exception)
            {
                return new List<Department>();
            }
        }

        public Department GetDepartment(int id)
        {
            try
            {
                return Db.Departments.FirstOrDefault(x => x.Id == id);
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
