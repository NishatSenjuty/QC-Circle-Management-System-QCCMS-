using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using QCCircleProject.Utilities;

namespace QCCircleProject.Models
{
    public class CompititionsMaster : BaseEntity
    {
        [Required]
        public int OrganizerId { get; set; }

        [ForeignKey("OrganizerId")]
        public Organizer Organizer { get; set; }

        [Column(TypeName = "nvarchar")]
        [MaxLength(100)]
        public string Information { get; set; }

        [MaxLength(100)]
        public string Remarks { get; set; }

        [Required]
        public ActiveStatus CompitionActiveStatus { get; set; } = ActiveStatus.Active;

        public List<CompititionDetails> CompititionDetailses { get; set; }

    }
}