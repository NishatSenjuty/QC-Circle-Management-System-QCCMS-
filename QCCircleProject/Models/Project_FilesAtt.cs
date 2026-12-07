using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QCCircleProject.Models
{
    public class Project_FilesAtt : BaseEntity
    {
        [Required]
        [Column(TypeName = "int")]
        public int ProjectMasterId { get; set; }

        [Column(TypeName = "nvarchar")]
        public string FileName { get; set; }

        [Column(TypeName = "nvarchar")]
        public string location { get; set; }

        public ActiveStatus ProjectActiveStatus { get; set; } = ActiveStatus.Active;

        [ForeignKey("ProjectMasterId")]
        public ProjectMaster ProjectMaster { get; set; }
    }
}