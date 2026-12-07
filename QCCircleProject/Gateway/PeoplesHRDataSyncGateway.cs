using OfficeOpenXml;
using QCCircleProject.Context;
using QCCircleProject.Models;
using QCCircleProject.Models.ViewModel;
using QCCircleProject.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;

namespace QCCircleProject.Gateway
{
    public class PeoplesHRDataSyncGateway
    {
        private const int S_SourceId = 3;
        private const string S_SourceName = "PeoplesHR";

        // Replace with however your other gateways create their context
        private readonly QCCircleProjectDBcontext _dbContext = new QCCircleProjectDBcontext();

         public PeoplesHRDataSyncGateway()
 {
     _dbContext.Database.CommandTimeout = 1000;
 }

    private class ExcelRow
        {
            public string EmployeeNumber { get; set; }
            public string FullName { get; set; }
            public string Department { get; set; }
            public DateTime? DateJoined { get; set; }
            public string Company { get; set; }
            public string Location { get; set; }
            public string HRStatus { get; set; }

            public string Phone { get; set; }
        }

        private static ActiveStatus ToActiveStatus(string hrStatus)
        {
            return string.Equals(hrStatus, "Active", StringComparison.OrdinalIgnoreCase)
                ? ActiveStatus.Active
                : ActiveStatus.Inactive;
        }

        public async Task<PeoplesHRReadExcelApiResponse> ReadDataFromExcelAsync(HttpPostedFileBase file)
        {
            var excelRows = new List<ExcelRow>();
            ExcelPackage.License.SetNonCommercialPersonal("QCCircleProject");

            using (var stream = new MemoryStream())
            {
                await file.InputStream.CopyToAsync(stream);
                stream.Position = 0;

                using (var package = new ExcelPackage(stream))
                {
                    var worksheet = package.Workbook.Worksheets.FirstOrDefault();

                    if (worksheet == null || worksheet.Dimension == null)
                    {
                        return new PeoplesHRReadExcelApiResponse
                        {
                            Success = false,
                            Message = "No data found in excel!"
                        };
                    }

                    int rowCount = worksheet.Dimension.Rows;

                    for (int row = 2; row <= rowCount; row++)
                    {
                        DateTime ? dateJoined = null;
                        var cell = worksheet.Cells[row, 7];
                        DateTime parsed;
                         if (cell.Value is DateTime)
                            dateJoined = (DateTime)cell.Value;
                         else if (DateTime.TryParseExact(cell.Text.Trim(), new[] { "dd/MM/yyyy", "d/M/yyyy", "dd-MM-yyyy" },
                        System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out parsed))
                            dateJoined = parsed;

                        excelRows.Add(new ExcelRow
                        {
                            EmployeeNumber = worksheet.Cells[row, 1].Text.Trim(),
                            FullName = worksheet.Cells[row, 2].Text.Trim(),
                            Department = worksheet.Cells[row, 5].Text.Trim(),
                            DateJoined = dateJoined,
                            Company = worksheet.Cells[row, 9].Text.Trim(),
                            Location = worksheet.Cells[row, 10].Text.Trim(),
                            HRStatus = worksheet.Cells[row, 11].Text.Trim(),
                            Phone = worksheet.Cells[row, 12].Text.Trim()
                        });
                    }
                }
            }

            if (excelRows.Count == 0)
            {
                return new PeoplesHRReadExcelApiResponse
                {
                    Success = false,
                    Message = "No data found in excel!"
                };
            }

            // Existing PeoplesHR employees, keyed by EmpId (first one wins if duplicates exist)
            var dbEmployees = await _dbContext.EmplyeeInformations
                .AsNoTracking()
                .Where(x => x.SourceId == S_SourceId)
                .ToListAsync();

            var dbDict = dbEmployees
                .Where(x => !string.IsNullOrWhiteSpace(x.EmployeeId))
                .GroupBy(x => x.EmployeeId.Trim())
                .ToDictionary(g => g.Key, g => g.First());

            var result = new List<PeoplesHREmployeeSyncResult>();

            foreach (var excel in excelRows)
            {
                var empId = excel.EmployeeNumber;
                if (string.IsNullOrEmpty(empId))
                    continue;

                var companyName = excel.Company + " (" + excel.Location + ")";
                var activeStatus = ToActiveStatus(excel.HRStatus);

                string syncStatus;
                EmployeeInformation db;
                if (!dbDict.TryGetValue(empId, out db))
                {
                    syncStatus = "NEW";
                }
                else
                {
                    bool isChanged =
                        db.CompanyName != companyName ||
                        db.DepartmentName != excel.Department ||
                        db.Name != excel.FullName ||
                        db.ActiveStatus != activeStatus;

                    syncStatus = isChanged ? "UPDATE" : "EXISTING";
                }

                result.Add(new PeoplesHREmployeeSyncResult
                {
                    SourceName = S_SourceName,
                    CompanyName = companyName,
                    DepartmentName = excel.Department,
                    EmpId = empId,
                    Name = excel.FullName,
                    Phone = excel.Phone,
                    JoinDate = excel.DateJoined,
                    ActiveStatus = activeStatus,
                    Status = activeStatus.ToString(),
                    SyncStatus = syncStatus
                });
            }

            return new PeoplesHRReadExcelApiResponse
            {
                Success = true,
                Data = result,
                Message = "Data retrieved successfully!"
            };
        }

        public async Task<PeoplesHRReadExcelApiResponse> SyncPeoplesHRData(PeoplesHRDataSyncResponse model)
        {
            var rows = model.Data
                .Where(s => s.SyncStatus != "EXISTING"
                         && !string.IsNullOrWhiteSpace(s.EmpId)
                         && !string.IsNullOrWhiteSpace(s.CompanyName)
                         && !string.IsNullOrWhiteSpace(s.DepartmentName))
                .ToList();

            if (rows.Count == 0)
            {
                return new PeoplesHRReadExcelApiResponse
                {
                    Success = true,
                    Message = "Nothing to sync."
                };
            }

            #region Company

            var companyNames = rows
                .Select(x => x.CompanyName.Trim().ToUpper())
                .Distinct()
                .ToList();

            var existingCompanySet = new HashSet<string>(
                await _dbContext.Companies
                    .Where(x => x.SourceId == S_SourceId)
                    .Select(x => x.CompanyName)
                    .ToListAsync(),
                StringComparer.OrdinalIgnoreCase);

            var newCompanies = new List<Company>();
            foreach (var name in companyNames)
            {
                if (!existingCompanySet.Add(name))
                    continue;

                newCompanies.Add(new Company
                {
                    CompanyName = name,
                    CompanyShortName = name,
                    SourceId = S_SourceId,
                    CompanyActiveStatus = ActiveStatus.Active,
                    ExternalId = "0",
                    InsertedDateTime = DateTime.Now,
                    UpdatedDateTime = DateTime.Now
                });
            }

            if (newCompanies.Any())
                _dbContext.Companies.AddRange(newCompanies);

            #endregion

            #region Department

            var departmentNames = rows
                .Select(x => x.DepartmentName.Trim().ToUpper())
                .Distinct()
                .ToList();

            var existingDepartmentSet = new HashSet<string>(
                await _dbContext.Departments
                    .Where(x => x.SourceId == S_SourceId)
                    .Select(x => x.Name)
                    .ToListAsync(),
                StringComparer.OrdinalIgnoreCase);

            var newDepartments = new List<Department>();
            foreach (var name in departmentNames)
            {
                if (!existingDepartmentSet.Add(name))
                    continue;

                newDepartments.Add(new Department
                {
                    Name = name,
                    SourceId = S_SourceId,
                    ActiveStatus = ActiveStatus.Active,
                    ExternalId = "0",
                    InsertedDateTime = DateTime.Now,
                    UpdatedDateTime = DateTime.Now
                });
            }

            if (newDepartments.Any())
                _dbContext.Departments.AddRange(newDepartments);

            await _dbContext.SaveChangesAsync();

            #endregion

            #region Employee

            _dbContext.Configuration.AutoDetectChangesEnabled = false;

            var employeeList = await _dbContext.EmplyeeInformations
                .Where(x => x.SourceId == S_SourceId)
                .ToListAsync();

            var employeeDict = employeeList
                .Where(x => !string.IsNullOrWhiteSpace(x.EmployeeId))
                .GroupBy(x => x.EmployeeId.Trim())
                .ToDictionary(g => g.Key, g => g.First());

            var companyMap = (await _dbContext.Companies
        .Where(x => x.SourceId == S_SourceId)
        .Select(x => new { x.Id, x.CompanyName })
        .ToListAsync())
    .GroupBy(x => x.CompanyName.Trim(), StringComparer.OrdinalIgnoreCase)
    .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);

            var departmentMap = (await _dbContext.Departments
                    .Where(x => x.SourceId == S_SourceId)
                    .Select(x => new { x.Id, x.Name })
                    .ToListAsync())
                .GroupBy(x => x.Name.Trim(), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);

            foreach (var item in rows)
            {
                var empId = item.EmpId.Trim();

                int companyId, departmentId;
                     if (!companyMap.TryGetValue(item.CompanyName.Trim(), out companyId) ||
               !departmentMap.TryGetValue(item.DepartmentName.Trim(), out departmentId))
                            continue;

                EmployeeInformation employee;
                if (!employeeDict.TryGetValue(empId, out employee))
                {
                    employee = new EmployeeInformation
                    {
                        EmployeeId = empId,
                        SourceId = S_SourceId,
                        InsertedDateTime = DateTime.Now
                    };
                    _dbContext.EmplyeeInformations.Add(employee);
                    employeeDict[empId] = employee;
                }

                employee.Name = item.Name;
                employee.ContactNo = item.Phone;
                employee.JD = item.JoinDate;
                employee.ActiveStatus = item.ActiveStatus;
                employee.CompanyName = item.CompanyName;
                employee.DepartmentName = item.DepartmentName;
                employee.ExternalCompanyId = 0;
                employee.ExternalDepartmentId = 0;
                employee.UpdatedDateTime = DateTime.Now;
                employee.CompanyId = companyId;
                employee.DepartmentId = departmentId;
            }

            #endregion

            _dbContext.Configuration.AutoDetectChangesEnabled = true;

            await _dbContext.SaveChangesAsync();

            return new PeoplesHRReadExcelApiResponse
            {
                Success = true,
                Message = "Sync data successfully!"
            };
        }
    }
}