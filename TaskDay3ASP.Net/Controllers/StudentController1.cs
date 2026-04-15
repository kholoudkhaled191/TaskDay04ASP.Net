using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using TaskDay3ASP.Net.Models;
using TaskDay3ASP.Net.ViewModels;

namespace TaskDay3ASP.Net.Controllers
{
    public class StudentController : Controller
    {
        StudentBL studentBL = new StudentBL();
        DepartmentBL deps=new DepartmentBL();

        public IActionResult Index()
        {
            List<Student> students = studentBL.GetAll();
           // List<Department> departments = deps.GetAll();
            

            return View("index", students);


        }

        public IActionResult Add()
        {
        
           
            StudentWithExterDep student = new StudentWithExterDep
            {
                
                DepartmentList = deps.GetAll() 


            };

            return View("add", student);
        }

        public IActionResult saveAdd(StudentWithExterDep studentViewModel)
        {
            if(studentViewModel != null)
            {
                Student newStudent = new Student
                {
                    Name = studentViewModel.Name,
                    Age = studentViewModel.age,
                    DepartmentId = studentViewModel.DepartmentId
                };
                studentBL.saveAdd(newStudent);
                return RedirectToAction("index");

            }

            studentViewModel.DepartmentList = deps.GetAll();
            return View("add", studentViewModel);






  

        }

        public IActionResult edit(int id)
        {
            var student = studentBL.GetById(id);
            StudentWithExterDep student1 = new StudentWithExterDep
            {
                Id = student.Id,
                Name = student.Name,
                age = student.Age,
                DepartmentId = student.DepartmentId,
                DepartmentList = deps.GetAll()
            };

            //if (student != null)
            //{
            //    var NewStudentViewModel = new StudentWithExterDep
            //    {
            //        Id = student.Id,
            //        Name = student.Name,
            //        age = student.Age,
            //        DepartmentId = student.DepartmentId,
            //        DepartmentList = deps.GetAll()
            //    };



                return View(student1);

            

         
        }

        public IActionResult Update(StudentWithExterDep student)
        {

                if(student != null)
                {
                    Student newStudent = new Student
                    {
                        Id = student.Id,
                        Name = student.Name,
                        Age = student.age,
                        DepartmentId = student.DepartmentId
                    };
                    studentBL.update(newStudent);
                    return RedirectToAction("index");
    
                }
    
                student.DepartmentList = deps.GetAll();
                return View("edit", student);

        }


        public IActionResult Delete(int id)
        {
            var student = studentBL.GetById(id);

            return View("delete",student);

        }

        [HttpPost]
        public IActionResult SaveDelete(int id)
        {
          studentBL.delete(id);
            return RedirectToAction("index");

        }

       

       

    }



}
