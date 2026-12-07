using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QCCircleProject.Models
{
    public class TeamMaster : BaseEntity
    {
        [Required]
        public int CompanyId { get; set; }

        [Required]
        public int LocationId { get; set; }

        [Required]
        public string TeamName { get; set; }


        public string Remarks { get; set; }

        public string Reason { get; set; }

        public ActiveStatus TeamActiveStatus { get; set; } = ActiveStatus.Active;

        //Navigation Property

        [ForeignKey("CompanyId")]
        public Company Company { get; set; }

        [ForeignKey("LocationId")]
        public Location Location { get; set; }

        public List<TeamDetails> TeamDetailses { get; set; }
    }
}