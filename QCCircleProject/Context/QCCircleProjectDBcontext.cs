
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Web;
using QCCircleProject.Models;
using System.Reflection.Emit;

namespace QCCircleProject.Context
{
    public class QCCircleProjectDBcontext : DbContext
    {
        public QCCircleProjectDBcontext() : base("QCCircleProjectDBcontext") 
        { 
        
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<ForeignKeyIndexConvention>();
            modelBuilder.Conventions.Remove<OneToManyCascadeDeleteConvention>();
            modelBuilder.Conventions.Remove<ManyToManyCascadeDeleteConvention>();

        }

        public DbSet<Company> Companies { get; set; }
        public DbSet<Department> Departments { get; set; } 
        public DbSet<Location> Locations { get; set; }
        public DbSet<Designation> Designations { get; set; }


        public DbSet<EmployeeInformation> EmplyeeInformations { get; set; }


        public DbSet<Floor> Floors { get; set; }
        public DbSet<SessionHistory> SessionHistories { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<EnrollCompanyLocationFloor> EnrollCompanyLocationFloors { get; set; }
        public DbSet<MenuCategory> MenuCategorys { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<EnrollMenu> EnrollMenus { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<LoginAttempt> LoginAttempt { get; set; }

        public DbSet<Section> Sections { get; set; }

        public DbSet<Organizer> Organizers { get; set; }

        public DbSet<TeamMaster> TeamMasters { get; set; }

        public DbSet<TeamDetails> TeamDetailses { get; set; }

        public DbSet<ProjectMaster> ProjectMaster { get; set; }

        public DbSet<ProjectDetails> ProjectDetailses { get; set; }

        public DbSet<ProjectStatusTracking> ProjectStatusTracking { get; set; }

        public DbSet<CompititionsMaster> CompititionsMasters { get; set; }

        public DbSet<CompititionDetails> CompititionDetailses { get; set; }


        public DbSet<FileAttach_ProjectStatusTracking> FileAttach_ProjectStatusTrackings { get; set; }

        public DbSet<Project_FilesAtt> Project_FilesAtts { get; set; }

    }
}