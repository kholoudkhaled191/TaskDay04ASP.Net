using System.ComponentModel.DataAnnotations.Schema;

namespace TaskDay3ASP.Net.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public Department? Department { get; set; }

        [ForeignKey("department")]
        public int DepartmentId { get; set; }
    }
}
