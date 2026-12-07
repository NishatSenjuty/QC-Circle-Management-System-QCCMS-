namespace QCCircleProject.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _Intigration : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Companies", "ExternalId", c => c.String(maxLength: 50));
            AddColumn("dbo.Companies", "SourceId", c => c.Int());
            AddColumn("dbo.EmployeeInformations", "SourceId", c => c.Int());
            AddColumn("dbo.EmployeeInformations", "ExternalId", c => c.Int());
            AddColumn("dbo.EmployeeInformations", "CompanyName", c => c.String(maxLength: 200));
            AddColumn("dbo.EmployeeInformations", "DepartmentName", c => c.String(maxLength: 200));
            AddColumn("dbo.EmployeeInformations", "ExternalCompanyId", c => c.Int());
            AddColumn("dbo.EmployeeInformations", "ExternalDepartmentId", c => c.Int());
            AddColumn("dbo.Departments", "ExternalId", c => c.String(maxLength: 50));
            AddColumn("dbo.Departments", "SourceId", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Departments", "SourceId");
            DropColumn("dbo.Departments", "ExternalId");
            DropColumn("dbo.EmployeeInformations", "ExternalDepartmentId");
            DropColumn("dbo.EmployeeInformations", "ExternalCompanyId");
            DropColumn("dbo.EmployeeInformations", "DepartmentName");
            DropColumn("dbo.EmployeeInformations", "CompanyName");
            DropColumn("dbo.EmployeeInformations", "ExternalId");
            DropColumn("dbo.EmployeeInformations", "SourceId");
            DropColumn("dbo.Companies", "SourceId");
            DropColumn("dbo.Companies", "ExternalId");
        }
    }
}
