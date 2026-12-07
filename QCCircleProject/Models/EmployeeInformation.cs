
using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QCCircleProject.Models
{
    public class EmployeeInformation : BaseEntity
    {
        [Required]
        [Column(TypeName = "nvarchar")]
        [MaxLength(50)]
        [Index("UK_Employee_Source", 1, IsUnique = true)]
        public string EmployeeId { get; set; }

        [Required]
        [Column(TypeName = "nvarchar")]
        [MaxLength(200)]
        public string Name { get; set; }

        [Column(TypeName = "nvarchar")]
        [MaxLength(8)]
        public string Gender { get; set; }

        [Column(TypeName = "nvarchar")]
        [MaxLength(3)]
        public string Grade { get; set; }

        [Column(TypeName = "nvarchar")]
        [MaxLength(25)]
        public string Religion { get; set; }

        [Column(TypeName = "nvarchar")]
        [MaxLength(100)]
        public string Email { get; set; }

        [Column(TypeName = "nvarchar")]
        public string Remarks { get; set; }

        [MaxLength(25)]
        public string ContactNo { get; set; }

        [Required]
        public ActiveStatus ActiveStatus { get; set; } = ActiveStatus.Active;

        [Required]
        public int CompanyId { get; set; }

        [ForeignKey("CompanyId")]
        public Company Company { get; set; }

        public int? LocationId { get; set; }

        [ForeignKey("LocationId")]
        public Location Location { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        [ForeignKey("DepartmentId")]
        public Department Department { get; set; }

        public int? DesignationId { get; set; }

        [ForeignKey("DesignationId")]
        public Designation Designation { get; set; }

        public int? SectionId { get; set; }

        [ForeignKey("SectionId")]
        public Section Section { get; set; }

        public DateTime? JD { get; set; }

        [NotMapped]
        public String JDStr { get; set; }

        [Index("UK_Employee_Source", 2, IsUnique = true)]
        public int? SourceId { get; set; }
        public int? ExternalId { get; set; }

        [Column(TypeName = "nvarchar")]
        [MaxLength(200)]
        public string CompanyName { get; set; }

        [Column(TypeName = "nvarchar")]
        [MaxLength(200)]
        public string DepartmentName { get; set; }

        public int? ExternalCompanyId { get; set; }
        public int? ExternalDepartmentId { get; set; }
    }
}