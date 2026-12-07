using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QCCircleProject.Models
{
    public class ProjectMaster : BaseEntity
    {
        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int TeamId { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [Required]
        [Index("ProjectTitleIndex", IsUnique = true)]
        [Column(TypeName = "nvarchar")]
        public string ProjectTitle { get; set; }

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
        public string location { get; set; }



        //Navigation Property

        [ForeignKey("CompanyId")]
        public Company Company { get; set; }

        [ForeignKey("TeamId")]
        public TeamMaster TeamMasters { get; set; }

        [ForeignKey("DepartmentId")]
        public Department Department { get; set; }

        public List<ProjectDetails> ProjectDetailses { get; set; }

        public List<Project_FilesAtt> Project_FilesAtts { get; set; }

    }
}