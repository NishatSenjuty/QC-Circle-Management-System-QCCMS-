namespace QCCircleProject.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _ProjectStatusTracking1210_v3 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProjectStatusTrackings", "DevelopedSituation", c => c.String());
            AddColumn("dbo.ProjectStatusTrackings", "AuditVerifiedTangibleProfit", c => c.String());
            AddColumn("dbo.ProjectStatusTrackings", "AuditedOn", c => c.DateTime());
            AddColumn("dbo.ProjectStatusTrackings", "TargetVsAchievement", c => c.String());
            AddColumn("dbo.ProjectStatusTrackings", "Achieved", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.ProjectStatusTrackings", "Achieved");
            DropColumn("dbo.ProjectStatusTrackings", "TargetVsAchievement");
            DropColumn("dbo.ProjectStatusTrackings", "AuditedOn");
            DropColumn("dbo.ProjectStatusTrackings", "AuditVerifiedTangibleProfit");
            DropColumn("dbo.ProjectStatusTrackings", "DevelopedSituation");
        }
    }
}
