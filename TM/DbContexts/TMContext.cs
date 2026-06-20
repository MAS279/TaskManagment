using Microsoft.EntityFrameworkCore;
using TM.Models;

namespace TM.DbContexts
{
    public class TMContext : DbContext
    {
        public TMContext (DbContextOptions<TMContext> options) : base(options)
        {

        }
        //tables
        public DbSet<Lookup>Lookups { get; set; }
        public DbSet<TM.Models.Task> Tasks { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Lookup>().HasData(
                new Lookup {Id = 1, MajorCode = 1, MinorCode = 0, Name = "Task Status"},
                new Lookup {Id = 2, MajorCode = 1, MinorCode = 1, Name = "Initiated"},
                new Lookup {Id = 3, MajorCode = 1, MinorCode = 2, Name = "In Progress"},
                new Lookup {Id = 4, MajorCode = 1, MinorCode = 3, Name = "Completed"},
                new Lookup {Id = 5, MajorCode = 1, MinorCode = 4, Name = "Cancelled"}
                );

            
        }

    }
  
}
//using HRMS.Models;
//using Microsoft.EntityFrameworkCore;

//namespace HRMS.DbContexts
//{
//    public class HRMSContext : DbContext
//    {
//        public HRMSContext(DbContextOptions<HRMSContext> options) : base(options)
//        {
//             options
//             Which Database : sql server , Oracle, MySql
//             Connection String : Server Name, Database Name....
//        }

//        seeding
//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            base.OnModelCreating(modelBuilder);

//            modelBuilder.Entity<Lookup>().HasData(

//                Employee Positions ( Major Code = 0 )
//                new Lookup { Id = 1, MajorCode = 0, MinorCode = 0, Name = "Employee Positions" },
//                new Lookup { Id = 2, MajorCode = 0, MinorCode = 1, Name = "HR" },
//                new Lookup { Id = 3, MajorCode = 0, MinorCode = 2, Name = "Manager" },
//                new Lookup { Id = 4, MajorCode = 0, MinorCode = 3, Name = "Developer" },

//                Department Types
//                new Lookup { Id = 5, MajorCode = 1, MinorCode = 0, Name = "Department Types" },
//                new Lookup { Id = 6, MajorCode = 1, MinorCode = 1, Name = "Finance" },
//                new Lookup { Id = 7, MajorCode = 1, MinorCode = 2, Name = "Adminstrative" },
//                new Lookup { Id = 8, MajorCode = 1, MinorCode = 3, Name = "Technical" }
//                );

//            modelBuilder.Entity<Users>().HasData(
//                new Users { Id = 1, UserName = "Admin", HashedPassword = "$2a$11$QSw8uVxvb8jyNH6N2s9DL.j58iTf97QZSD1DhxtbJZTpUsAOJ38XW", IsAdmin = true }
//                );

//            modelBuilder.Entity<Employee>().HasIndex(x => x.UserId).IsUnique(); // one to one relationship
//            modelBuilder.Entity<Users>().HasIndex(x => x.UserName).IsUnique();
//        }




//         Tables
//        public DbSet<Employee> Employee { get; set; }
//        public DbSet<Department> Department { get; set; }
//        public DbSet<Lookup> Lookups { get; set; }
//        public DbSet<Users> Users { get; set; }
//    }
//}

