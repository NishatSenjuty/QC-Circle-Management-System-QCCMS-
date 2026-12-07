using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace QCCircleProject.Models
{
    public class ProjectDetails : BaseEntity
    {
        [Required]
        public int ProjectMasterId { get; set; }

        [Required]
        public int EmpUserId { get; set; }

        [NotMapped]
        public String EmployeeId { get; set; }

        public ActiveStatus TeamEmpActiveStatus { get; set; } = ActiveStatus.Active;


        //Navigation Property
        [ForeignKey("ProjectMasterId")]
        public ProjectMaster ProjectMaster { get; set; }

        [ForeignKey("EmpUserId")]
        public EmployeeInformation EmployeeInformations { get; set; }
    }
}