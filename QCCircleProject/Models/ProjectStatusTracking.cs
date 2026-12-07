using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using QCCircleProject.Utilities;

namespace QCCircleProject.Models
{
    public class ProjectStatusTracking : BaseEntity
    {
        [Required]
        public int CompanyId { get; set; }

        //[Required]
        //public int LocationId { get; set; }

        [Required]
        public int TeamId { get; set; }

        [Required]
        public int ProjectMasterId { get; set; }

        [Required]
        public int SectionId { get; set; }

        [Column(TypeName = "nvarchar")]
        public string Remarks { get; set; }

        [Required]
        public ActiveStatus ProjectActiveStatus { get; set; }

        public DateTime? StartDate { get; set; }

        [NotMapped]
        public String StartDateStr { get; set; }

        public DateTime? EndDate { get; set; }

        [NotMapped]
        public String EndDateStr { get; set; }


        [Column(TypeName = "nvarchar")]
        public string DataCollecting { get; set; }

        [Column(TypeName = "nvarchar")]
        public string TargetSetting { get; set; }

        [Column(TypeName = "nvarchar")]
        public string SOPformalization { get; set; }

        [Column(TypeName = "nvarchar")]
        public string SOPactivation { get; set; }


        [Column(TypeName = "nvarchar")]
        public string ProjectImprovmentBefore { get; set; }

        [Column(TypeName = "nvarchar")]
        public string ProjectImprovmentAfter { get; set; }


        public string DevelopedSituation { get; set; }
        public string AuditVerifiedTangibleProfit { get; set; }
        public DateTime? AuditedOn { get; set; }
        [NotMapped]
        public string AuditedOnStr { get; set; }
        public string TargetVsAchievement { get; set; }
        public string Achieved { get; set; }




        [ForeignKey("CompanyId")]
        public Company Company { get; set; }

        //[ForeignKey("LocationId")]
        //public Location Location { get; set; }

        [ForeignKey("TeamId")]
        public TeamMaster TeamMasters { get; set; }

        [ForeignKey("ProjectMasterId")]
        public ProjectMaster ProjectMasters { get; set; }

        [ForeignKey("SectionId")]
        public Section Section { get; set; }

        public List<FileAttach_ProjectStatusTracking> FileAttach_ProjectStatusTrackings { get; set; }

    }
}