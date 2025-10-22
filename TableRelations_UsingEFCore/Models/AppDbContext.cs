using Microsoft.EntityFrameworkCore;

namespace TableRelations_UsingEFCore.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        //one to one
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> Profiles { get; set; }

        //one to many
        public DbSet<Authors> NewAuthors { get; set; }
        
        public DbSet<Books> NewBooks { get; set; }

        //many to many
        public DbSet<Employees> NewEmployees { get; set; }
        public DbSet<Projects> NewProjects { get; set; }

        public DbSet<EmployeesInProject> EmployeesInProject { get; set; }

    }
}
