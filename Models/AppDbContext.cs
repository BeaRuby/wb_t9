using System.Collections.Generic;
using System.Data.Entity;
using UniversityStudentManagement.Models;

namespace UniversityStudentManagement.Models
{
    public class AppDbContext : DbContext
    {
        
        public AppDbContext() : base("name=DefaultConnection") { }

        
        public DbSet<UniversityCampus> Campuses { get; set; }
        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
         
            modelBuilder.Entity<Student>()
                .HasRequired(s => s.Campus)
                .WithMany(c => c.Students)
                .HasForeignKey(s => s.CampusId)
                .WillCascadeOnDelete(false); 
        }
    }
}