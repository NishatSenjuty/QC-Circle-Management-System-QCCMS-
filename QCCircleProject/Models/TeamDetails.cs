using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace QCCircleProject.Models
{
    public class TeamDetails : BaseEntity
    {
        [Required]
        public int TeamMasterId { get; set; } 

        [Required]
        public int EmpUserId { get; set; }

        [NotMapped]
        public String EmployeeId { get; set; }

        //public string Reason { get; set; }

        public ActiveStatus TeamEmpActiveStatus { get; set; } = ActiveStatus.Active;


        //Navigation Property
        [ForeignKey("TeamMasterId")]
        public TeamMaster TeamMasters { get; set; }

        [ForeignKey("EmpUserId")]
        public EmployeeInformation EmployeeInformations { get; set; }
    }
}