namespace E_Commerce.DAL.Entity
{
    public class Employee
    {
        public Employee(string name, decimal salary,string createdBy)
        {
            Name = name;
            Salary = salary;
            CreatedBy = createdBy;
            CreatedOn = DateTime.Now;
        }

        public int Id { get; private set; }
        public string Name{ get; private set; }
        public decimal Salary { get; private set; }
        public string Image { get; private set; }
        public DateTime CreatedOn { get; private set; }
        public DateTime? UpdatedOn { get; private set; }
        public DateTime? DeletedOn { get; private set; }
        public string? CreatedBy { get; private set; }
        public string? UpdatedBy { get; private set; }
        public string? DeletedBy { get; private set; }
        public bool IsDeleted { get; private set; }

        public int DepartmentId { get; private set; }

        public Department Department { get; private set; }
        public bool Update(string name,decimal salary,string modifiedUser)
        {
            if (salary!=null)
            {
                Name = name;
                UpdatedBy = modifiedUser;
                UpdatedOn = DateTime.Now;
                Salary = salary;
                return true;
            }
            return false;
        }
        public bool ToggleStatus(string deletedUser)
        {
            if (!deletedUser.IsNullOrEmpty())
            {
                IsDeleted = !IsDeleted;
                DeletedBy = deletedUser;
                DeletedOn = DateTime.Now;
                return true;
            }
            return false;
        }

    }
}
