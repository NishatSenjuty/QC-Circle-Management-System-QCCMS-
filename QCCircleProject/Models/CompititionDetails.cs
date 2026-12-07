using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QCCircleProject.Models
{
    public class CompititionDetails : BaseEntity
    {
        [Required]
        public int CompititionMasterId { get; set; }

        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int TeamId { get; set; }

        public int Position { get; set; }

        [MaxLength(100)]
        public string Remarks { get; set; }

        [ForeignKey("TeamId")]
        public TeamMaster TeamMaster { get; set; }

        [ForeignKey("CompanyId")]
        public Company Company { get; set; }

        [ForeignKey("CompititionMasterId")]
        public CompititionsMaster CompititionsMaster { get; set; }
    }
}