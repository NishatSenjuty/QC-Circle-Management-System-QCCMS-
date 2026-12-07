using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using QCCircleProject.Utilities;

namespace QCCircleProject.Models
{
    public class FileAttach_ProjectStatusTracking : BaseEntity
    {
        [Required]
        [Column(TypeName = "int")]
        public int ProjectTrackingId { get; set; }

        [Column(TypeName = "nvarchar")]
        public string FileName { get; set; }

        [Column(TypeName = "nvarchar")]
        public string location { get; set; }

        public ActiveStatus ProjectActiveStatus { get; set; } = ActiveStatus.Active;

        [ForeignKey("ProjectTrackingId")]
        public ProjectStatusTracking ProjectStatusTracking { get; set; }
    }
}