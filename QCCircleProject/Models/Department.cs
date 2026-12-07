using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QCCircleProject.Models
{
    public class Department : BaseEntity
    {
        [Required]
        [Column(TypeName = "nvarchar")]
        [MaxLength(60)]
        [Index("UK_Department_Name_Source", 1, IsUnique = true)]
        public string Name { get; set; }


        [Required]
        public ActiveStatus ActiveStatus { get; set; } = ActiveStatus.Active;

         [Column(TypeName = "nvarchar")]
        [MaxLength(50)]
        public string ExternalId { get; set; }

        [Index("UK_Department_Name_Source", 2, IsUnique = true)]
        public int? SourceId { get; set; }
    }
}