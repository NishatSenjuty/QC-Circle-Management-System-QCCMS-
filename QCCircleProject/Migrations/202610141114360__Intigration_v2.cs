namespace QCCircleProject.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _Intigration_v2 : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Companies", "CompanyName");
            DropIndex("dbo.Companies", "UK_CompanyName");
            DropIndex("dbo.Companies", "CompanyShortName");
            DropIndex("dbo.Companies", "UK_CompanyShortName");
            DropIndex("dbo.EmployeeInformations", "EmployeeId");
            DropIndex("dbo.Departments", "Name");
            CreateIndex("dbo.Companies", new[] { "CompanyName", "SourceId" }, unique: true, name: "UK_Company_Name_Source");
            CreateIndex("dbo.Companies", new[] { "CompanyShortName", "SourceId", "ExternalId" }, unique: true, name: "UK_Company_ShortName_Source");
            CreateIndex("dbo.EmployeeInformations", new[] { "EmployeeId", "SourceId" }, unique: true, name: "UK_Employee_Source");
            CreateIndex("dbo.Departments", new[] { "Name", "SourceId" }, unique: true, name: "UK_Department_Name_Source");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Departments", "UK_Department_Name_Source");
            DropIndex("dbo.EmployeeInformations", "UK_Employee_Source");
            DropIndex("dbo.Companies", "UK_Company_ShortName_Source");
            DropIndex("dbo.Companies", "UK_Company_Name_Source");
            CreateIndex("dbo.Departments", "Name", unique: true, name: "Name");
            CreateIndex("dbo.EmployeeInformations", "EmployeeId", unique: true, name: "EmployeeId");
            CreateIndex("dbo.Companies", "CompanyShortName", unique: true, name: "UK_CompanyShortName");
            CreateIndex("dbo.Companies", "CompanyShortName", unique: true, name: "CompanyShortName");
            CreateIndex("dbo.Companies", "CompanyName", unique: true, name: "UK_CompanyName");
            CreateIndex("dbo.Companies", "CompanyName", unique: true, name: "CompanyName");
        }
    }
}
