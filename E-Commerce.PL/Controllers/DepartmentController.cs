using E_Commerce.BLL.ModelVM.Department;

namespace E_Commerce.PL.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentService departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            this.departmentService = departmentService;
        }

        public IActionResult Index()
        {
            var result = departmentService.GetAllDepartments();
            return View(result);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateDepartmentVM model)
        {
            if (ModelState.IsValid)
            {
                var response = departmentService.AddDepartment(model);
                if (!response.IsHaveError)
                    return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public IActionResult Edit(int id)
        {
            var result = departmentService.GetDepartmentById(id);
            if (result.result == null)
                return NotFound();

            var vm = new UpdateDepartmentVM {  Name = result.result.Name };
            return View(vm);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(UpdateDepartmentVM model)
        {
            if (ModelState.IsValid)
            {
                var response = departmentService.UpdateDepartment(model);
                if (!response.IsHaveError)
                    return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public IActionResult Delete(int id)
        {
            var result = departmentService.GetDepartmentById(id);
            if (result.result == null)
                return NotFound();

            return View(result.result);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var response = departmentService.DeleteDepartment(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
