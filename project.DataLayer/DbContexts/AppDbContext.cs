using Microsoft.EntityFrameworkCore;
using project.DataLayer.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace project.DataLayer.DbContexts
{
    public class AppDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=SchoolDb;Trusted_Connection=True;TrustServerCertificate=True");
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Master> Masters { get; set; }
        public DbSet<StudentTerm> StudentTerms { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Term> Terms { get; set; }
    }
}
