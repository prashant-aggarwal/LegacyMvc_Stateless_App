using AwsModernizationPoc.Models;
using AwsModernizationPoc.Services;
using Microsoft.AspNetCore.Mvc;

using Microsoft.AspNetCore.Mvc.ModelBinding;


namespace AwsModernizationPoc.Controllers
{
    public class DepartmentController : Controller
    {
        // GET: Department
        public ActionResult Index()
        {
            var departments = EmployeeDataService.GetAllDepartments();
            return View(departments);
        }

        // GET: Department/Details/5
        public ActionResult Details(int id)
        {
            var department = EmployeeDataService.GetDepartmentById(id);
            if (department == null)
            {
                TempData["ErrorMessage"] = "Department not found.";
                return RedirectToAction("Index");
            }
            return View(department);
        }

        // GET: Department/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Department/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Department department)
        {
            if (ModelState.IsValid)
            {
                EmployeeDataService.AddDepartment(department);
                TempData["SuccessMessage"] = $"Department {department.Name} created successfully.";
                return RedirectToAction("Index");
            }
            return View(department);
        }

        // GET: Department/Edit/5
        public ActionResult Edit(int id)
        {
            var department = EmployeeDataService.GetDepartmentById(id);
            if (department == null)
            {
                TempData["ErrorMessage"] = "Department not found.";
                return RedirectToAction("Index");
            }
            return View(department);
        }

        // POST: Department/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Department department)
        {
            if (ModelState.IsValid)
            {
                EmployeeDataService.UpdateDepartment(department);
                TempData["SuccessMessage"] = $"Department {department.Name} updated successfully.";
                return RedirectToAction("Index");
            }
            return View(department);
        }

        // GET: Department/Delete/5
        public ActionResult Delete(int id)
        {
            var department = EmployeeDataService.GetDepartmentById(id);
            if (department == null)
            {
                TempData["ErrorMessage"] = "Department not found.";
                return RedirectToAction("Index");
            }
            return View(department);
        }

        // POST: Department/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            if (EmployeeDataService.DepartmentHasEmployees(id))
            {
                TempData["ErrorMessage"] = "Cannot delete department with assigned employees.";
                return RedirectToAction("Index");
            }

            var department = EmployeeDataService.GetDepartmentById(id);
            if (department != null)
            {
                EmployeeDataService.DeleteDepartment(id);
                TempData["SuccessMessage"] = $"Department {department.Name} deleted successfully.";
            }
            return RedirectToAction("Index");
        }
    }
}
