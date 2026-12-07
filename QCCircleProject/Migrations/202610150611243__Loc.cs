namespace QCCircleProject.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _Loc : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Locations", "LocationName");
            DropIndex("dbo.Locations", "UK_LocationName_CompanyId");
            AlterColumn("dbo.Locations", "LocationName", c => c.String(nullable: false, maxLength: 500));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Locations", "LocationName", c => c.String(nullable: false, maxLength: 50));
            CreateIndex("dbo.Locations", "LocationName", unique: true, name: "UK_LocationName_CompanyId");
            CreateIndex("dbo.Locations", "LocationName", unique: true, name: "LocationName");
        }
    }
}
