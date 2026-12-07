namespace QCCircleProject.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _Team1210_v2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.TeamDetails", "Reason", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.TeamDetails", "Reason");
        }
    }
}
