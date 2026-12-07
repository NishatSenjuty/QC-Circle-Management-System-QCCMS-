namespace QCCircleProject.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _Loc1 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.EmployeeInformations", "ContactNo", c => c.String(maxLength: 25));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.EmployeeInformations", "ContactNo", c => c.String(nullable: false, maxLength: 20));
        }
    }
}
