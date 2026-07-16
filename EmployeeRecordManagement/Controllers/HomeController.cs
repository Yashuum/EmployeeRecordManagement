using EmployeeRecordManagement.Models;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeRecordManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly EmployeeDbContext _context;

        public HomeController(EmployeeDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalEmployees = _context.Employees.Count();
            ViewBag.TotalDepartments = _context.Departments.Count();
            return View();
        }
    }
}