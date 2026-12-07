using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QCCircleProject.Models
{
    public class Section : BaseEntity
    {
        [Required]
        [Column(TypeName = "nvarchar")]
        [MaxLength(50)]
        [Index("SectionName", 1, IsUnique = true)]
        public string SectionName { get; set; }

        public ActiveStatus SectionActiveStatus { get; set; } = ActiveStatus.Active;
    }
}