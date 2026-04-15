using TaskDay3ASP.Net.Data.DbContexts;

namespace TaskDay3ASP.Net.Models
{
    public class DepartmentBL
    {
        DepDbContext DepDbContext= new DepDbContext();

        public List<Department> GetAll()
        {
            return DepDbContext.departments.ToList();
        }
        public Department getId(int id)
        {
            return DepDbContext.departments.FirstOrDefault(d => d.Id == id);
        }

        public void Add(Department department)
        {
            if(department != null)
            {
                DepDbContext.Add(department);
                DepDbContext.SaveChanges();
            }

        }



    }
}
