namespace E_Commerce.BLL.ModelVM.Employee
{
    public class UpdateEmployeeVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public string UpdatedBy { get; set; }
        public int DepartmentId { get; set; }
        public IFormFile? Image { get; set; }
        

    }
}
