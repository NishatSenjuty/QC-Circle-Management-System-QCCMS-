namespace QCCircleProject.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _Intigration_v3 : DbMigration
    {
        public override void Up()
        {
            DropIndex("dbo.Companies", "UK_Company_Name_Source");
            AlterColumn("dbo.Companies", "CompanyName", c => c.String(nullable: false, maxLength: 200));
            CreateIndex("dbo.Companies", new[] { "CompanyName", "SourceId" }, unique: true, name: "UK_Company_Name_Source");
        }
        
        public override void Down()
        {
            DropIndex("dbo.Companies", "UK_Company_Name_Source");
            AlterColumn("dbo.Companies", "CompanyName", c => c.String(nullable: false, maxLength: 60));
            CreateIndex("dbo.Companies", new[] { "CompanyName", "SourceId" }, unique: true, name: "UK_Company_Name_Source");
        }
    }
}
