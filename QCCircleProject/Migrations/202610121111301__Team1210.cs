namespace QCCircleProject.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _Team1210 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.TeamMasters", "LocationId", c => c.Int(nullable: false));
            AddForeignKey("dbo.TeamMasters", "LocationId", "dbo.Locations", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TeamMasters", "LocationId", "dbo.Locations");
            DropColumn("dbo.TeamMasters", "LocationId");
        }
    }
}
