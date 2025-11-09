namespace E_Commerce.PL.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService employee;
        private readonly IDepartmentService departmentService;
        public EmployeeController(IEmployeeService employee,IDepartmentService departmentService)
        {
            this.employee = employee;
            this.departmentService = departmentService;
        }

        public IActionResult Index()
        {
            var result = employee.GetActiveEmployees();
            return View(result);
        }


        public IActionResult Details(int id)
        {
            var result = employee.GetEmployeeById(id);
            if (result.result == null)
                return NotFound();

            return View(result.result);
        }


        [HttpGet]
        public IActionResult Create()
        {
            var departments = departmentService.GetAllDepartments();

            if (!departments.IsHaveError && departments.result != null)
            {
                ViewBag.Departments = new SelectList(departments.result, "Id", "Name");
            }
            else
            {
                ViewBag.Departments = new SelectList(Enumerable.Empty<SelectListItem>());
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateEmployeeVM model)
        {
            if (ModelState.IsValid)
            {
                if (model.Image != null)
                {
                    var fileName = Upload.UploadFile("uploads/employees", model.Image);
                    model.ImagePath = fileName;
                }
                model.CreatedBy = User?.Identity?.Name ?? "System";
                var response = employee.AddEmployee(model);
                if (!response.IsHaveError)
                    return RedirectToAction(nameof(Index));
            }

            var departments = departmentService.GetAllDepartments();
            if (!departments.IsHaveError && departments.result != null)
            {
                ViewBag.Departments = new SelectList(departments.result, "Id", "Name", model.DepartmentId);
            }
            else
            {
                ViewBag.Departments = new SelectList(Enumerable.Empty<SelectListItem>());
            }

            return View(model); 
        }


        [HttpGet]
        public IActionResult Edit(int id)
        {
            var result = employee.GetEmployeeById(id);
            if (result.result == null)
                return NotFound();

            var vm = new UpdateEmployeeVM
            {
                Id = result.result.Id,
                Name = result.result.Name,
                Salary = result.result.Salary,
                DepartmentId = result.result.DepartmentId
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UpdateEmployeeVM model)
        {
            if (ModelState.IsValid)
            {
                var response = employee.UpdateEmployee(model);
                if (!response.IsHaveError)
                    return RedirectToAction(nameof(Index));
            }

            return View(model);
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            var result = employee.GetEmployeeById(id);
            if (result.result == null)
                return NotFound();

            return View(result.result);
        }

        [HttpPost, ActionName("DeleteConfirmed")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var response = employee.DeleteEmployee(id, "System");
            return RedirectToAction(nameof(Index));
        }
    }
}
