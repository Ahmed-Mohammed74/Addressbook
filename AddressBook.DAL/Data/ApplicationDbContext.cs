using AddressBook.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace AddressBook.DAL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<JobTitle> JobTitles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Contact>()
                .HasOne(c => c.JobTitle)
                .WithMany(j => j.Contacts)
                .HasForeignKey(c => c.JobTitleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Contact>()
                .HasOne(c => c.Department)
                .WithMany(d => d.Contacts)
                .HasForeignKey(c => c.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data
            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, DepartmentName = "IT", CreatedDate = DateTime.Now },
                new Department { DepartmentId = 2, DepartmentName = "HR", CreatedDate = DateTime.Now },
                new Department { DepartmentId = 3, DepartmentName = "Finance", CreatedDate = DateTime.Now },
                new Department { DepartmentId = 4, DepartmentName = "Marketing", CreatedDate = DateTime.Now }
            );

            modelBuilder.Entity<JobTitle>().HasData(
                new JobTitle { JobTitleId = 1, TitleName = "Software Engineer", CreatedDate = DateTime.Now },
                new JobTitle { JobTitleId = 2, TitleName = "Senior Developer", CreatedDate = DateTime.Now },
                new JobTitle { JobTitleId = 3, TitleName = "HR Manager", CreatedDate = DateTime.Now },
                new JobTitle { JobTitleId = 4, TitleName = "Accountant", CreatedDate = DateTime.Now },
                new JobTitle { JobTitleId = 5, TitleName = "Marketing Specialist", CreatedDate = DateTime.Now }
            );
        }
    }
}