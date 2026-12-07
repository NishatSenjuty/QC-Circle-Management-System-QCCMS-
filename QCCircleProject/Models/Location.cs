using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QCCircleProject.Models
{
    public class Location : BaseEntity
    {

        [Required]
        [Column(TypeName = "int")]
        public int CompanyId { get; set; }

        [Required]
        [MaxLength(500)]
        public string LocationName { get; set; }

        [Required]
        public ActiveStatus LocationActiveStatus { get; set; } = ActiveStatus.Active;


        [ForeignKey("CompanyId")]
        public Company Company { get; set; }

        public List<Floor> Floors { get; set; }

    }
}