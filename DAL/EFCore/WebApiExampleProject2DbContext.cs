using Microsoft.EntityFrameworkCore;
using WebApiExamplePoject2.Entities;

namespace WebApiExamplePoject2.DAL.EFCore
{
    public class WebApiExampleProject2DbContext : DbContext
    {
        public WebApiExampleProject2DbContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Student> Students { get; set; }
    }
}
