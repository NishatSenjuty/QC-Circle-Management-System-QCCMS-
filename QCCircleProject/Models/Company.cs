using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QCCircleProject.Models
{
    public class Company : BaseEntity
    {
        [Required]
        [Column(TypeName = "nvarchar")]
        [MaxLength(200)]
        [Index("UK_Company_Name_Source", 1, IsUnique = true)]
        public string CompanyName { get; set; }

        [Required]
        [Column(TypeName = "nvarchar")]
        [MaxLength(100)]
        [Index("UK_Company_ShortName_Source", 1, IsUnique = true)]
        public string CompanyShortName { get; set; }
   

        [Required]
        public ActiveStatus CompanyActiveStatus { get; set; } = ActiveStatus.Active;

        public List<Location> Locations { get; set; }

        [Column(TypeName = "nvarchar")]
        [MaxLength(50)]
        [Index("UK_Company_ShortName_Source", 3, IsUnique = true)]
        public string ExternalId { get; set; }

        [Index("UK_Company_Name_Source", 2, IsUnique = true)]
        [Index("UK_Company_ShortName_Source", 2, IsUnique = true)]
        public int? SourceId { get; set; }
    }
}