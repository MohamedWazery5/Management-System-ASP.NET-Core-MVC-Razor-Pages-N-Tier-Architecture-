namespace E_Commerce.BLL.Service.Implementation
{
    public class EmployeeService: IEmployeeService
    {
        private readonly IEmployeeRepo employeeRepo;
        private readonly IMapper mapper;
        public EmployeeService(IEmployeeRepo employeeRepo, IMapper mapper )
        {
            this.employeeRepo = employeeRepo;
            this.mapper = mapper;
        }

        public Response<bool> AddEmployee(CreateEmployeeVM model)
        {
            try
            {
                var employee = new Employee(model.Name, model.Salary, model.CreatedBy);

                if (!string.IsNullOrEmpty(model.ImagePath))
                {
                    employee.GetType()
                            .GetProperty("Image")?
                            .SetValue(employee, model.ImagePath);
                }


                employee.GetType()
                        .GetProperty("DepartmentId")?
                        .SetValue(employee, model.DepartmentId);

                var result = employeeRepo.AddEmployee(employee);

                return new Response<bool>(result, result ? null : "Employee not added", !result);
            }
            catch (Exception ex)
            {
                return new Response<bool>(false, ex.Message, true);
            }
        }

        public Response<bool> UpdateEmployee(UpdateEmployeeVM model)
        {
            try
            {
                var existing = employeeRepo.GetEmployeeById(model.Id);
                if (existing == null)
                    return new Response<bool>(false, "Employee not found", true);

                var updated = existing.Update(model.Name, model.Salary, model.UpdatedBy);
                if (!updated)
                    return new Response<bool>(false, "Update failed", true);

                existing.GetType()
                        .GetProperty("DepartmentId")?
                        .SetValue(existing, model.DepartmentId);

                if (model.Image is not null)
                {
                    var fileName = Upload.UploadFile("Employees", model.Image);
                    existing.GetType()
                            .GetProperty("Image")?
                            .SetValue(existing, fileName);
                }

                var result = employeeRepo.UpdateEmployee(existing);
                return new Response<bool>(result, result ? null : "Update failed", !result);
            }
            catch (Exception ex)
            {
                return new Response<bool>(false, ex.Message, true);
            }
        }

        public Response<GetEmployeeVM> GetEmployeeById(int id)
        {
            try
            {
                var employee = employeeRepo.GetEmployeeById(id);
                if (employee == null)
                    return new Response<GetEmployeeVM>(null, "Employee not found", true);

                var mapped = mapper.Map<GetEmployeeVM>(employee);
                return new Response<GetEmployeeVM>(mapped, null, false);
            }
            catch (Exception ex)
            {
                return new Response<GetEmployeeVM>(null, ex.Message, true);
            }
        }

        public Response<bool> DeleteEmployee(int id, string deletedBy)
        {
            try
            {
                var employee = employeeRepo.GetEmployeeById(id);
                if (employee == null)
                    return new Response<bool>(false, "Employee not found", true);

                var toggled = employee.ToggleStatus(deletedBy);
                if (!toggled)
                    return new Response<bool>(false, "Toggle failed", true);

                var result = employeeRepo.UpdateEmployee(employee);
                return new Response<bool>(result, result ? null : "Delete operation failed", !result);
            }
            catch (Exception ex)
            {
                return new Response<bool>(false, ex.Message, true);
            }
        }

        public Response<List<GetEmployeeVM>> GetActiveEmployees()
        {
            try
            {
                var result = employeeRepo.GetAllEmployees(emp => emp.IsDeleted==false);
                //List<GetEmployeeVM> mappedResult = new List<GetEmployeeVM>();
                //foreach(var emp in result)
                //{
                //    mappedResult.Add(new GetEmployeeVM() { Id=emp.Id,Name=emp.Name});
                //}


                var mappedResult = mapper.Map<List<GetEmployeeVM>>(result);

                return new Response<List<GetEmployeeVM>>(mappedResult, null, false);
            }
            catch (Exception ex)
            {

                return new Response<List<GetEmployeeVM>>(null,ex.Message,true) ;
            }
        }


        public Response<List<GetEmployeeVM>> GetNotActiveEmployees()
        {
            try
            {
                var result = employeeRepo.GetAllEmployees(emp => emp.IsDeleted == true);
                List<GetEmployeeVM> mappedResult = new List<GetEmployeeVM>();
                foreach (var emp in result)
                {
                    mappedResult.Add(new GetEmployeeVM() { Id = emp.Id, Name = emp.Name });
                }
                return new Response<List<GetEmployeeVM>>(mappedResult, null, false);
            }
            catch (Exception ex)
            {

                return new Response<List<GetEmployeeVM>>(null,ex.Message,true);
            }
        }

    }
}
