using AwsModernizationPoc.Models;
using AwsModernizationPoc.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc.Rendering;

using Microsoft.AspNetCore.Mvc.ModelBinding;


namespace AwsModernizationPoc.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult Index(string searchTerm)
        {
            var employees = string.IsNullOrWhiteSpace(searchTerm)
                ? EmployeeDataService.GetAllEmployees()
                : EmployeeDataService.SearchEmployees(searchTerm);

            ViewBag.SearchTerm = searchTerm;
            return View(employees);
        }

        // GET: Employee/Details/5
        public ActionResult Details(int id)
        {
            var employee = EmployeeDataService.GetEmployeeById(id);
            if (employee == null)
            {
                TempData["ErrorMessage"] = "Employee not found.";
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        // GET: Employee/Create
        public ActionResult Create()
        {
            ViewBag.Departments = new SelectList(EmployeeDataService.GetAllDepartments(), "Id", "Name");
            return View();
        }

        // POST: Employee/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                EmployeeDataService.AddEmployee(employee);
                TempData["SuccessMessage"] = $"Employee {employee.FirstName} {employee.LastName} created successfully.";
                return RedirectToAction("Index");
            }

            ViewBag.Departments = new SelectList(EmployeeDataService.GetAllDepartments(), "Id", "Name", employee.DepartmentId);
            return View(employee);
        }

        // GET: Employee/Edit/5
        public ActionResult Edit(int id)
        {
            var employee = EmployeeDataService.GetEmployeeById(id);
            if (employee == null)
            {
                TempData["ErrorMessage"] = "Employee not found.";
                return RedirectToAction("Index");
            }

            ViewBag.Departments = new SelectList(EmployeeDataService.GetAllDepartments(), "Id", "Name", employee.DepartmentId);
            return View(employee);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                EmployeeDataService.UpdateEmployee(employee);
                TempData["SuccessMessage"] = $"Employee {employee.FirstName} {employee.LastName} updated successfully.";
                return RedirectToAction("Index");
            }

            ViewBag.Departments = new SelectList(EmployeeDataService.GetAllDepartments(), "Id", "Name", employee.DepartmentId);
            return View(employee);
        }

        // GET: Employee/Delete/5
        public ActionResult Delete(int id)
        {
            var employee = EmployeeDataService.GetEmployeeById(id);
            if (employee == null)
            {
                TempData["ErrorMessage"] = "Employee not found.";
                return RedirectToAction("Index");
            }
            return View(employee);
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var employee = EmployeeDataService.GetEmployeeById(id);
            if (employee != null)
            {
                EmployeeDataService.DeleteEmployee(id);
                TempData["SuccessMessage"] = $"Employee {employee.FirstName} {employee.LastName} deleted successfully.";
            }
            return RedirectToAction("Index");
        }
    }
}
