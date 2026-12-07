using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QCCircleProject.Models
{
    public class Organizer : BaseEntity
    {
        [Required]
        [Column(TypeName = "nvarchar")]
        [MaxLength(60)]
        [Index(nameof(OrganizerName), IsUnique = true)]
        [Index("UK_OrganizerName", IsUnique = true)]
        public string OrganizerName { get; set; }


        [Required]
        [Column(TypeName = "nvarchar")]
        [MaxLength(50)]
        public string Venue { get; set; }

        [Required]
        [Column(TypeName = "nvarchar")]
        [MaxLength(50)]
        public string EventName { get; set; }

        public DateTime? EventDate { get; set; }
        [NotMapped]
        public String EventDateStr { get; set; }

        [Required]
        [Column(TypeName = "nvarchar")]
        [MaxLength(10)]
        public string OrganizerType { get; set; }

        [Required]
        public ActiveStatus ActiveStatus { get; set; } = ActiveStatus.Active;
    }
}