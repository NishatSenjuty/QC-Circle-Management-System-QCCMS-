namespace QCCircleProject.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _EmployeeLocation1210 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.EmployeeInformations", "LocationId", c => c.Int(nullable: false));
            AddForeignKey("dbo.EmployeeInformations", "LocationId", "dbo.Locations", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.EmployeeInformations", "LocationId", "dbo.Locations");
            DropColumn("dbo.EmployeeInformations", "LocationId");
        }
    }
}
