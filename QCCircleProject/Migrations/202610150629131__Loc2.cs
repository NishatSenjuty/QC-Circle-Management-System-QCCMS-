namespace QCCircleProject.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _Loc2 : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.EmployeeInformations", "UK_Employee_Source");
            AlterColumn("dbo.EmployeeInformations", "EmployeeId", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.EmployeeInformations", "Name", c => c.String(nullable: false, maxLength: 200));
            AlterColumn("dbo.EmployeeInformations", "Religion", c => c.String(maxLength: 25));
            CreateIndex("dbo.EmployeeInformations", new[] { "EmployeeId", "SourceId" }, unique: true, name: "UK_Employee_Source");
        }
        
        public override void Down()
        {
            DropIndex("dbo.EmployeeInformations", "UK_Employee_Source");
            AlterColumn("dbo.EmployeeInformations", "Religion", c => c.String(maxLength: 15));
            AlterColumn("dbo.EmployeeInformations", "Name", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.EmployeeInformations", "EmployeeId", c => c.String(nullable: false, maxLength: 10));
            CreateIndex("dbo.EmployeeInformations", new[] { "EmployeeId", "SourceId" }, unique: true, name: "UK_Employee_Source");
        }
    }
}
