using TaskDay3ASP.Net.Models;

namespace TaskDay3ASP.Net.ViewModels
{
    public class StudentWithExterDep
    {

        public int Id { get; set; }
        public string Name { get; set; }

        public int age { get; set; }


        public  int DepartmentId { get; set; }

        public List<Department> DepartmentList { get; set; }

       
    }
}
