namespace QCCircleProject.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class _QCCircle_v1 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Companies",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CompanyName = c.String(nullable: false, maxLength: 60),
                        CompanyShortName = c.String(nullable: false, maxLength: 100),
                        CompanyActiveStatus = c.Int(nullable: false),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.CompanyName, unique: true, name: "CompanyName")
                .Index(t => t.CompanyName, unique: true, name: "UK_CompanyName")
                .Index(t => t.CompanyShortName, unique: true, name: "CompanyShortName")
                .Index(t => t.CompanyShortName, unique: true, name: "UK_CompanyShortName");
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        UserNo = c.Int(nullable: false, identity: true),
                        FullName = c.String(nullable: false, maxLength: 255),
                        UserName = c.String(nullable: false, maxLength: 255),
                        Email = c.String(maxLength: 255),
                        ContactNo = c.String(maxLength: 20),
                        UserRoleId = c.Int(nullable: false),
                        PassPhrase = c.String(nullable: false),
                        AddedDateTime = c.DateTime(nullable: false),
                        UserStatus = c.Int(nullable: false),
                        UserEmailStatus = c.Int(nullable: false),
                        InsertedBy = c.Int(),
                    })
                .PrimaryKey(t => t.UserNo)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.UserRoles", t => t.UserRoleId)
                .Index(t => t.UserName, unique: true, name: "UK_User_UserName")
                .Index(t => t.UserRoleId, name: "FK_User_UserRoleId");
            
            CreateTable(
                "dbo.EnrollCompanyLocationFloors",
                c => new
                    {
                        EnrollCompanyLocationFloorId = c.Int(nullable: false, identity: true),
                        UserNo = c.Int(nullable: false),
                        CompanyId = c.Int(nullable: false),
                        LocationId = c.Int(nullable: false),
                        FloorId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.EnrollCompanyLocationFloorId)
                .ForeignKey("dbo.Companies", t => t.CompanyId)
                .ForeignKey("dbo.Floors", t => t.FloorId)
                .ForeignKey("dbo.Locations", t => t.LocationId)
                .ForeignKey("dbo.Users", t => t.UserNo)
                .Index(t => new { t.UserNo, t.CompanyId, t.LocationId, t.FloorId }, unique: true, name: "UK_EnrollCompanyLocationFloor");
            
            CreateTable(
                "dbo.Floors",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FloorName = c.String(nullable: false, maxLength: 50),
                        CompanyId = c.Int(nullable: false),
                        LocationId = c.Int(nullable: false),
                        FloorActiveStatus = c.Int(nullable: false),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Companies", t => t.CompanyId)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.Locations", t => t.LocationId)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => new { t.FloorName, t.CompanyId, t.LocationId }, unique: true, name: "UK_FloorName_CompanyId_LocationId");
            
            CreateTable(
                "dbo.Locations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CompanyId = c.Int(nullable: false),
                        LocationName = c.String(nullable: false, maxLength: 50),
                        LocationActiveStatus = c.Int(nullable: false),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Companies", t => t.CompanyId)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.LocationName, unique: true, name: "LocationName")
                .Index(t => t.LocationName, unique: true, name: "UK_LocationName_CompanyId");
            
            CreateTable(
                "dbo.EnrollMenus",
                c => new
                    {
                        EnrollMenuId = c.Int(nullable: false, identity: true),
                        UserNo = c.Int(nullable: false),
                        MenuItemId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.EnrollMenuId)
                .ForeignKey("dbo.MenuItems", t => t.MenuItemId)
                .ForeignKey("dbo.Users", t => t.UserNo)
                .Index(t => new { t.UserNo, t.MenuItemId }, unique: true, name: "UK_EnrollMenu");
            
            CreateTable(
                "dbo.MenuItems",
                c => new
                    {
                        MenuItemId = c.Int(nullable: false, identity: true),
                        MenuItemName = c.String(nullable: false, maxLength: 55),
                        MenuItemShortName = c.String(nullable: false, maxLength: 25),
                        MenuCategoryId = c.Int(),
                    })
                .PrimaryKey(t => t.MenuItemId)
                .ForeignKey("dbo.MenuCategories", t => t.MenuCategoryId)
                .Index(t => t.MenuItemShortName, unique: true, name: "UK_MenuItemShortName");
            
            CreateTable(
                "dbo.MenuCategories",
                c => new
                    {
                        MenuCategoryId = c.Int(nullable: false, identity: true),
                        MenuCategoryTitle = c.String(nullable: false, maxLength: 100),
                        MenuCategoryDisplayIndex = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.MenuCategoryId);
            
            CreateTable(
                "dbo.UserRoles",
                c => new
                    {
                        UserRoleId = c.Int(nullable: false, identity: true),
                        UserRoleTitle = c.String(nullable: false, maxLength: 100),
                        ParentUserRoleId = c.Int(),
                    })
                .PrimaryKey(t => t.UserRoleId)
                .ForeignKey("dbo.UserRoles", t => t.ParentUserRoleId);
            
            CreateTable(
                "dbo.CompititionDetails",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CompititionMasterId = c.Int(nullable: false),
                        CompanyId = c.Int(nullable: false),
                        TeamId = c.Int(nullable: false),
                        Position = c.Int(nullable: false),
                        Remarks = c.String(maxLength: 100),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Companies", t => t.CompanyId)
                .ForeignKey("dbo.CompititionsMasters", t => t.CompititionMasterId)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.TeamMasters", t => t.TeamId)
                .ForeignKey("dbo.Users", t => t.UpdatedBy);
            
            CreateTable(
                "dbo.CompititionsMasters",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrganizerId = c.Int(nullable: false),
                        Information = c.String(maxLength: 100),
                        Remarks = c.String(maxLength: 100),
                        CompitionActiveStatus = c.Int(nullable: false),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.Organizers", t => t.OrganizerId)
                .ForeignKey("dbo.Users", t => t.UpdatedBy);
            
            CreateTable(
                "dbo.Organizers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        OrganizerName = c.String(nullable: false, maxLength: 60),
                        Venue = c.String(nullable: false, maxLength: 50),
                        EventName = c.String(nullable: false, maxLength: 50),
                        EventDate = c.DateTime(),
                        OrganizerType = c.String(nullable: false, maxLength: 10),
                        ActiveStatus = c.Int(nullable: false),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.OrganizerName, unique: true, name: "OrganizerName")
                .Index(t => t.OrganizerName, unique: true, name: "UK_OrganizerName");
            
            CreateTable(
                "dbo.TeamMasters",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CompanyId = c.Int(nullable: false),
                        TeamName = c.String(nullable: false),
                        Remarks = c.String(),
                        TeamActiveStatus = c.Int(nullable: false),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Companies", t => t.CompanyId)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.Users", t => t.UpdatedBy);
            
            CreateTable(
                "dbo.TeamDetails",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        TeamMasterId = c.Int(nullable: false),
                        EmpUserId = c.Int(nullable: false),
                        TeamEmpActiveStatus = c.Int(nullable: false),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.EmployeeInformations", t => t.EmpUserId)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.TeamMasters", t => t.TeamMasterId)
                .ForeignKey("dbo.Users", t => t.UpdatedBy);
            
            CreateTable(
                "dbo.EmployeeInformations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        EmployeeId = c.String(nullable: false, maxLength: 10),
                        Name = c.String(nullable: false, maxLength: 50),
                        Gender = c.String(maxLength: 8),
                        Grade = c.String(maxLength: 3),
                        Religion = c.String(maxLength: 15),
                        Email = c.String(maxLength: 100),
                        Remarks = c.String(maxLength: 4000),
                        ContactNo = c.String(nullable: false, maxLength: 20),
                        ActiveStatus = c.Int(nullable: false),
                        CompanyId = c.Int(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                        DesignationId = c.Int(nullable: false),
                        SectionId = c.Int(),
                        JD = c.DateTime(),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Companies", t => t.CompanyId)
                .ForeignKey("dbo.Departments", t => t.DepartmentId)
                .ForeignKey("dbo.Designations", t => t.DesignationId)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.Sections", t => t.SectionId)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.EmployeeId, unique: true, name: "EmployeeId");
            
            CreateTable(
                "dbo.Departments",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 60),
                        ActiveStatus = c.Int(nullable: false),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.Name, unique: true, name: "Name");
            
            CreateTable(
                "dbo.Designations",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        DesignationName = c.String(nullable: false, maxLength: 50),
                        DesignationActiveStatus = c.Int(nullable: false),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.DesignationName, unique: true, name: "DesignationName");
            
            CreateTable(
                "dbo.Sections",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        SectionName = c.String(nullable: false, maxLength: 50),
                        SectionActiveStatus = c.Int(nullable: false),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.SectionName, unique: true, name: "SectionName");
            
            CreateTable(
                "dbo.FileAttach_ProjectStatusTracking",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProjectTrackingId = c.Int(nullable: false),
                        FileName = c.String(maxLength: 4000),
                        location = c.String(maxLength: 4000),
                        ProjectActiveStatus = c.Int(nullable: false),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.ProjectStatusTrackings", t => t.ProjectTrackingId)
                .ForeignKey("dbo.Users", t => t.UpdatedBy);
            
            CreateTable(
                "dbo.ProjectStatusTrackings",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CompanyId = c.Int(nullable: false),
                        TeamId = c.Int(nullable: false),
                        ProjectMasterId = c.Int(nullable: false),
                        SectionId = c.Int(nullable: false),
                        Remarks = c.String(maxLength: 4000),
                        ProjectActiveStatus = c.Int(nullable: false),
                        StartDate = c.DateTime(),
                        EndDate = c.DateTime(),
                        DataCollecting = c.String(maxLength: 4000),
                        TargetSetting = c.String(maxLength: 4000),
                        SOPformalization = c.String(maxLength: 4000),
                        SOPactivation = c.String(maxLength: 4000),
                        ProjectImprovmentBefore = c.String(maxLength: 4000),
                        ProjectImprovmentAfter = c.String(maxLength: 4000),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Companies", t => t.CompanyId)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.ProjectMasters", t => t.ProjectMasterId)
                .ForeignKey("dbo.Sections", t => t.SectionId)
                .ForeignKey("dbo.TeamMasters", t => t.TeamId)
                .ForeignKey("dbo.Users", t => t.UpdatedBy);
            
            CreateTable(
                "dbo.ProjectMasters",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        CompanyId = c.Int(nullable: false),
                        TeamId = c.Int(nullable: false),
                        DepartmentId = c.Int(nullable: false),
                        ProjectTitle = c.String(nullable: false, maxLength: 4000),
                        Remarks = c.String(maxLength: 4000),
                        ProjectActiveStatus = c.Int(nullable: false),
                        StartDate = c.DateTime(),
                        EndDate = c.DateTime(),
                        location = c.String(maxLength: 4000),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Companies", t => t.CompanyId)
                .ForeignKey("dbo.Departments", t => t.DepartmentId)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.TeamMasters", t => t.TeamId)
                .ForeignKey("dbo.Users", t => t.UpdatedBy)
                .Index(t => t.ProjectTitle, unique: true, name: "ProjectTitleIndex");
            
            CreateTable(
                "dbo.Project_FilesAtt",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProjectMasterId = c.Int(nullable: false),
                        FileName = c.String(maxLength: 4000),
                        location = c.String(maxLength: 4000),
                        ProjectActiveStatus = c.Int(nullable: false),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.ProjectMasters", t => t.ProjectMasterId)
                .ForeignKey("dbo.Users", t => t.UpdatedBy);
            
            CreateTable(
                "dbo.ProjectDetails",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProjectMasterId = c.Int(nullable: false),
                        EmpUserId = c.Int(nullable: false),
                        TeamEmpActiveStatus = c.Int(nullable: false),
                        InsertedBy = c.Int(),
                        InsertedDateTime = c.DateTime(nullable: false),
                        UpdatedBy = c.Int(),
                        UpdatedDateTime = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.EmployeeInformations", t => t.EmpUserId)
                .ForeignKey("dbo.Users", t => t.InsertedBy)
                .ForeignKey("dbo.ProjectMasters", t => t.ProjectMasterId)
                .ForeignKey("dbo.Users", t => t.UpdatedBy);
            
            CreateTable(
                "dbo.LoginAttempts",
                c => new
                    {
                        LoginAttemptFromSessionId = c.Int(nullable: false, identity: true),
                        UserNo = c.Int(nullable: false),
                        AttemptType = c.String(nullable: false, maxLength: 10),
                        LoginDateTime = c.DateTime(nullable: false),
                        Browser = c.String(maxLength: 55),
                        OperatingSystem = c.String(maxLength: 55),
                        IPaddress = c.String(maxLength: 25),
                        LoginAttemptNo = c.String(nullable: false, maxLength: 20),
                    })
                .PrimaryKey(t => t.LoginAttemptFromSessionId)
                .ForeignKey("dbo.Users", t => t.UserNo)
                .Index(t => t.LoginAttemptFromSessionId, unique: true, name: "LoginAttemptFromSessionId");
            
            CreateTable(
                "dbo.SessionHistories",
                c => new
                    {
                        SessionHistoryId = c.Int(nullable: false, identity: true),
                        UserNo = c.Int(nullable: false),
                        SessionType = c.String(nullable: false, maxLength: 10),
                        CreatedDateTime = c.DateTime(nullable: false),
                        Browser = c.String(maxLength: 55),
                        OperatingSystem = c.String(maxLength: 55),
                        IPaddress = c.String(maxLength: 25),
                    })
                .PrimaryKey(t => t.SessionHistoryId)
                .ForeignKey("dbo.Users", t => t.UserNo);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SessionHistories", "UserNo", "dbo.Users");
            DropForeignKey("dbo.LoginAttempts", "UserNo", "dbo.Users");
            DropForeignKey("dbo.FileAttach_ProjectStatusTracking", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.ProjectStatusTrackings", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.ProjectStatusTrackings", "TeamId", "dbo.TeamMasters");
            DropForeignKey("dbo.ProjectStatusTrackings", "SectionId", "dbo.Sections");
            DropForeignKey("dbo.ProjectStatusTrackings", "ProjectMasterId", "dbo.ProjectMasters");
            DropForeignKey("dbo.ProjectMasters", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.ProjectMasters", "TeamId", "dbo.TeamMasters");
            DropForeignKey("dbo.ProjectDetails", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.ProjectDetails", "ProjectMasterId", "dbo.ProjectMasters");
            DropForeignKey("dbo.ProjectDetails", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.ProjectDetails", "EmpUserId", "dbo.EmployeeInformations");
            DropForeignKey("dbo.Project_FilesAtt", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.Project_FilesAtt", "ProjectMasterId", "dbo.ProjectMasters");
            DropForeignKey("dbo.Project_FilesAtt", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.ProjectMasters", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.ProjectMasters", "DepartmentId", "dbo.Departments");
            DropForeignKey("dbo.ProjectMasters", "CompanyId", "dbo.Companies");
            DropForeignKey("dbo.ProjectStatusTrackings", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.FileAttach_ProjectStatusTracking", "ProjectTrackingId", "dbo.ProjectStatusTrackings");
            DropForeignKey("dbo.ProjectStatusTrackings", "CompanyId", "dbo.Companies");
            DropForeignKey("dbo.FileAttach_ProjectStatusTracking", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.CompititionDetails", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.CompititionDetails", "TeamId", "dbo.TeamMasters");
            DropForeignKey("dbo.TeamMasters", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.TeamDetails", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.TeamDetails", "TeamMasterId", "dbo.TeamMasters");
            DropForeignKey("dbo.TeamDetails", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.TeamDetails", "EmpUserId", "dbo.EmployeeInformations");
            DropForeignKey("dbo.EmployeeInformations", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.EmployeeInformations", "SectionId", "dbo.Sections");
            DropForeignKey("dbo.Sections", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.Sections", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.EmployeeInformations", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.EmployeeInformations", "DesignationId", "dbo.Designations");
            DropForeignKey("dbo.Designations", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.Designations", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.EmployeeInformations", "DepartmentId", "dbo.Departments");
            DropForeignKey("dbo.Departments", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.Departments", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.EmployeeInformations", "CompanyId", "dbo.Companies");
            DropForeignKey("dbo.TeamMasters", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.TeamMasters", "CompanyId", "dbo.Companies");
            DropForeignKey("dbo.CompititionDetails", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.CompititionsMasters", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.CompititionsMasters", "OrganizerId", "dbo.Organizers");
            DropForeignKey("dbo.Organizers", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.Organizers", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.CompititionsMasters", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.CompititionDetails", "CompititionMasterId", "dbo.CompititionsMasters");
            DropForeignKey("dbo.CompititionDetails", "CompanyId", "dbo.Companies");
            DropForeignKey("dbo.Companies", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.Companies", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.Users", "UserRoleId", "dbo.UserRoles");
            DropForeignKey("dbo.UserRoles", "ParentUserRoleId", "dbo.UserRoles");
            DropForeignKey("dbo.Users", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.EnrollMenus", "UserNo", "dbo.Users");
            DropForeignKey("dbo.MenuItems", "MenuCategoryId", "dbo.MenuCategories");
            DropForeignKey("dbo.EnrollMenus", "MenuItemId", "dbo.MenuItems");
            DropForeignKey("dbo.EnrollCompanyLocationFloors", "UserNo", "dbo.Users");
            DropForeignKey("dbo.EnrollCompanyLocationFloors", "LocationId", "dbo.Locations");
            DropForeignKey("dbo.EnrollCompanyLocationFloors", "FloorId", "dbo.Floors");
            DropForeignKey("dbo.Floors", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.Locations", "UpdatedBy", "dbo.Users");
            DropForeignKey("dbo.Locations", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.Floors", "LocationId", "dbo.Locations");
            DropForeignKey("dbo.Locations", "CompanyId", "dbo.Companies");
            DropForeignKey("dbo.Floors", "InsertedBy", "dbo.Users");
            DropForeignKey("dbo.Floors", "CompanyId", "dbo.Companies");
            DropForeignKey("dbo.EnrollCompanyLocationFloors", "CompanyId", "dbo.Companies");
            DropIndex("dbo.LoginAttempts", "LoginAttemptFromSessionId");
            DropIndex("dbo.ProjectMasters", "ProjectTitleIndex");
            DropIndex("dbo.Sections", "SectionName");
            DropIndex("dbo.Designations", "DesignationName");
            DropIndex("dbo.Departments", "Name");
            DropIndex("dbo.EmployeeInformations", "EmployeeId");
            DropIndex("dbo.Organizers", "UK_OrganizerName");
            DropIndex("dbo.Organizers", "OrganizerName");
            DropIndex("dbo.MenuItems", "UK_MenuItemShortName");
            DropIndex("dbo.EnrollMenus", "UK_EnrollMenu");
            DropIndex("dbo.Locations", "UK_LocationName_CompanyId");
            DropIndex("dbo.Locations", "LocationName");
            DropIndex("dbo.Floors", "UK_FloorName_CompanyId_LocationId");
            DropIndex("dbo.EnrollCompanyLocationFloors", "UK_EnrollCompanyLocationFloor");
            DropIndex("dbo.Users", "FK_User_UserRoleId");
            DropIndex("dbo.Users", "UK_User_UserName");
            DropIndex("dbo.Companies", "UK_CompanyShortName");
            DropIndex("dbo.Companies", "CompanyShortName");
            DropIndex("dbo.Companies", "UK_CompanyName");
            DropIndex("dbo.Companies", "CompanyName");
            DropTable("dbo.SessionHistories");
            DropTable("dbo.LoginAttempts");
            DropTable("dbo.ProjectDetails");
            DropTable("dbo.Project_FilesAtt");
            DropTable("dbo.ProjectMasters");
            DropTable("dbo.ProjectStatusTrackings");
            DropTable("dbo.FileAttach_ProjectStatusTracking");
            DropTable("dbo.Sections");
            DropTable("dbo.Designations");
            DropTable("dbo.Departments");
            DropTable("dbo.EmployeeInformations");
            DropTable("dbo.TeamDetails");
            DropTable("dbo.TeamMasters");
            DropTable("dbo.Organizers");
            DropTable("dbo.CompititionsMasters");
            DropTable("dbo.CompititionDetails");
            DropTable("dbo.UserRoles");
            DropTable("dbo.MenuCategories");
            DropTable("dbo.MenuItems");
            DropTable("dbo.EnrollMenus");
            DropTable("dbo.Locations");
            DropTable("dbo.Floors");
            DropTable("dbo.EnrollCompanyLocationFloors");
            DropTable("dbo.Users");
            DropTable("dbo.Companies");
        }
    }
}
