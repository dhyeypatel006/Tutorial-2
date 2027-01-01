using Microsoft.AspNetCore.Mvc;
using Tutorial_2.Models;

namespace Tutorial_2.Controllers
{
    public class EmployeeController : Controller
    {
        private const int BaseSalary = 55000;
        private static readonly List<Employee> employees = new()
        {
            new Employee { Id = 101, Name = "Dhyey", Department = "CE", salary = 50000 },
            new Employee { Id = 102, Name = "Vatsal", Department = "IT", salary = 45000 },
            new Employee { Id = 103, Name = "Divyesh", Department = "Management", salary = 55000}
        };

        public ViewResult Index()
        {
            return View(employees);
        }
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return RedirectToAction("Index");
            }

            var emp = employees.FirstOrDefault(e => e.Id == id);
            if (emp == null)
            {
                return NotFound();
            }

            return View(emp);
        }

        // ContentResult -> /Employee/Department
        public ContentResult Department()
        {
            return Content("Departments: CE, IT, Management");
        }

        // JsonResult -> /Employee/EmployeeJson or /Employee/EmployeeJson/101
        public JsonResult EmployeeJson(int? id)
        {
            if (id == null)
            {
                return Json(employees);
            }

            var emp = employees.FirstOrDefault(e => e.Id == id);
            if (emp == null)
            {
                Response.StatusCode = 404;
                return Json(new { message = "Employee not found" });
            }

            return Json(emp);
        }

        public RedirectToActionResult GoToHome()
        {
            return RedirectToAction("Index");
        }
    }
}
