using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskDay3ASP.Net.Data.DbContexts;
using TaskDay3ASP.Net.Models;
using TaskDay3ASP.Net.ViewModels;

namespace TaskDay3ASP.Net.Controllers
{
    public class DepartmentController:Controller


    {

        DepartmentBL deps = new DepartmentBL();
        DepDbContext DepDbContext = new DepDbContext();

        //[HttpPost]
        public IActionResult Index()
        {
            List<Department> departments = deps.GetAll();
            return View("Index", departments);
            

        }

        public IActionResult Details(int id)
        {
           


            var dept = DepDbContext.departments
        .Include(d => d.Students)
        .FirstOrDefault(d => d.Id == id);


            var students = dept.Students
                .Where(s => s.Age > 25)
                .Select(s => s.Name)
                .ToList();

            string state = dept.Students.Count > 50 ? "Main" : "Branch";

            DepWithExtraViewModel DepView = new DepWithExtraViewModel()
            {
                DepartmentName = dept.Name,
                StudentsNames = students,
                DepartmentState = state
            };
            return View(DepView);


        }

        public IActionResult Add()
        {
            return View("Add");

        }

        [HttpPost]
        public IActionResult saveAdd(Department department)
        {
            deps.Add(department);
            return RedirectToAction("index");

        }

    




    }
}
