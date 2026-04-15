using Microsoft.EntityFrameworkCore;
using TaskDay3ASP.Net.Data.DbContexts;
using TaskDay3ASP.Net.ViewModels;

namespace TaskDay3ASP.Net.Models
{
    public class StudentBL
    {
        DepDbContext DepDbContext = new DepDbContext();

        public List<Student> GetAll()
        {
            return DepDbContext.students.Include(s => s.Department).ToList();

        }
        public Student GetById(int id)
        {
            return DepDbContext.students.FirstOrDefault(s => s.Id == id);

        }

        public void saveAdd(Student student)
        {
            DepDbContext.Add(student);
            DepDbContext.SaveChanges();

        }
        public Student edit(int id)
        {
            return DepDbContext.students.Find(id);
        }

        public void update(Student student)
        {
             
            DepDbContext.students.Update(student);
            DepDbContext.SaveChanges();
        }

        public void delete(int id)
        {
            DepDbContext.Remove(DepDbContext.students.FirstOrDefault(s => s.Id == id));
            DepDbContext.SaveChanges();
        }

     
    }
}
