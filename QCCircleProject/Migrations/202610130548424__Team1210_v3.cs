namespace QCCircleProject.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _Team1210_v3 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.TeamMasters", "Reason", c => c.String());
            DropColumn("dbo.TeamDetails", "Reason");
        }
        
        public override void Down()
        {
            AddColumn("dbo.TeamDetails", "Reason", c => c.String());
            DropColumn("dbo.TeamMasters", "Reason");
        }
    }
}
