namespace E_Commerce.BLL.ModelVM.Employee
{
    public class CreateEmployeeVM
    {
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
        public IFormFile? Image { get; set; } 
        public string? ImagePath { get; set; }
        public string? CreatedBy { get; set; }
    }
}
