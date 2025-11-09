namespace E_Commerce.DAL.Entity
{
    public class Department
    {
        public int Id { get; private set; }
        public string Name{ get; private set; }
        public string Area { get;  private set; }
        public ICollection<Employee> Employees { get; private set; } = new HashSet<Employee>();
        public Department(string name, string area)
        {
            Name = name;
            Area = area;
        }
    }
}
