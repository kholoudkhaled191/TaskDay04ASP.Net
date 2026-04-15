namespace TaskDay3ASP.Net.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string MgrName { get; set; }
        public List<Student> Students { get; set; }
    }
}
