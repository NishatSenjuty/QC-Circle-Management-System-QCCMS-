using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace QCCircleProject.Models.ViewModel
{
    public class PeoplesHREmployeeSyncResult
    {
        public string SourceName { get; set; }
        public string CompanyName { get; set; }
        public string DepartmentName { get; set; }
        public string EmpId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public DateTime? JoinDate { get; set; }
        public ActiveStatus ActiveStatus { get; set; }
        public string Status { get; set; }
        public string SyncStatus { get; set; }  
    }

    public class PeoplesHRDataSyncResponse
    {
        public List<PeoplesHREmployeeSyncResult> Data { get; set; }
    }

    public class PeoplesHRReadExcelApiResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public List<PeoplesHREmployeeSyncResult> Data { get; set; }
    }
}