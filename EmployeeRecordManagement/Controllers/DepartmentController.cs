using EmployeeRecordManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeRecordManagement.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly EmployeeDbContext _context;

        public DepartmentController(EmployeeDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var departments = _context.Departments.ToList();
            return View(departments);
        }

        public IActionResult Details(int id)
        {
            var department = _context.Departments.Find(id);

            if (department == null)
                return NotFound();

            return View(department);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Department department)
        {
            if (ModelState.IsValid)
            {
                _context.Departments.Add(department);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(department);
        }

        public IActionResult Edit(int id)
        {
            var department = _context.Departments.Find(id);

            if (department == null)
                return NotFound();

            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Department department)
        {
            if (ModelState.IsValid)
            {
                _context.Departments.Update(department);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(department);
        }

        public IActionResult Delete(int id)
        {
            var department = _context.Departments.Find(id);

            if (department == null)
                return NotFound();

            return View(department);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, Department department)
        {
            var data = _context.Departments.Find(id);

            if (data != null)
            {
                _context.Departments.Remove(data);
                _context.SaveChanges();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}