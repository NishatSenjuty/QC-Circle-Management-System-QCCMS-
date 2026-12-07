namespace QCCircleProject.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _Intigration_v4 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.EmployeeInformations", "LocationId", c => c.Int());
            AlterColumn("dbo.EmployeeInformations", "DesignationId", c => c.Int());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.EmployeeInformations", "DesignationId", c => c.Int(nullable: false));
            AlterColumn("dbo.EmployeeInformations", "LocationId", c => c.Int(nullable: false));
        }
    }
}
