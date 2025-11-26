using System.Data.Entity.Migrations;
using UniversityStudentManagement.Models;

namespace UniversityStudentManagement.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<UniversityStudentManagement.Models.AppDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(UniversityStudentManagement.Models.AppDbContext context)
        {
            
            context.Campuses.AddOrUpdate(c => c.Name,
                new UniversityCampus { Id = 1, Name = "Main Campus" },
                new UniversityCampus { Id = 2, Name = "East Campus" },
                new UniversityCampus { Id = 3, Name = "West Campus" }
            );

           
            context.Students.AddOrUpdate(s => s.Name,
                new Student { Id = 1, Name = "Zhang San", Address = "Beijing", CampusId = 1 },
                new Student { Id = 2, Name = "Li Si", Address = "Shanghai", CampusId = 2 },
                new Student { Id = 3, Name = "Wang Wu", Address = "Guangzhou", CampusId = 1 }
            );
        }
    }
}