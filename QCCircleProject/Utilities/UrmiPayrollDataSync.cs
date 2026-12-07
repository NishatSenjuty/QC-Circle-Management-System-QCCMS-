using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace QCCircleProject.Utilities
{
    public class UrmiPayrollDataSync
    {
        // 👇 Adjust these two to real Ids in your DB
        private const int DefaultLocationId = 1;
        private const int DefaultDesignationId = 1;
        private const int DefaultCompanyId = 1;   
        private const int DefaultDepartmentId = 1;

        public async Task SyncPayrollData()
        {
            string grievanceDBConnection = ConfigurationManager.ConnectionStrings["QCCircleProjectDBcontext"].ConnectionString;

            var payrollConnections = new List<(string Conn, int Source)>
            {
                (ConfigurationManager.ConnectionStrings["URMI_FTMLG_PayrollConnection"]?.ConnectionString, 1),
                (ConfigurationManager.ConnectionStrings["URMI_FTMLT_PayrollConnection"]?.ConnectionString, 2),
                (ConfigurationManager.ConnectionStrings["URMI_UGL_PayrollConnection"]?.ConnectionString, 4),
                (ConfigurationManager.ConnectionStrings["URMI_UHM_PayrollConnection"]?.ConnectionString, 5),
                (ConfigurationManager.ConnectionStrings["URMI_HOs_PayrollConnection"]?.ConnectionString, 6)
            };

            foreach (var db in payrollConnections)
            {
                if (string.IsNullOrEmpty(db.Conn)) continue;

                await SyncCompany(db.Conn, grievanceDBConnection, db.Source);
                await SyncDepartment(db.Conn, grievanceDBConnection, db.Source);
                //await SyncEmployee(db.Conn, grievanceDBConnection, db.Source);

                try
                {
                    await SyncEmployee(db.Conn, grievanceDBConnection, db.Source);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("EMP SYNC FAILED source " + db.Source + ": " + ex.Message);
                    throw;
                }
            }
        }

        private string GetCompanyShortName(int sourceId)
        {
            if (sourceId == 1 || sourceId == 2) return "FTML";
            //if (sourceId == 3) return "UGL";
            if (sourceId == 4) return "UGL";
            if (sourceId == 5) return "UHM";
            if (sourceId == 6) return "HO";
            return "";
        }

        // ============================================================
        // SYNC COMPANY  →  Companies
        // ============================================================
        private async Task SyncCompany(string sourceConn, string grievanceDBConn, int sourceId)
        {
            using (SqlConnection source = new SqlConnection(sourceConn))
            using (SqlConnection master = new SqlConnection(grievanceDBConn))
            {
                await source.OpenAsync();
                await master.OpenAsync();

                using (SqlCommand cmd = new SqlCommand("SELECT CompId, CompName FROM dbo.tblComp", source))
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                using (SqlCommand upsert = new SqlCommand(@"
                    MERGE Companies AS target
                    USING (SELECT @ExternalId AS ExternalId, @SourceId AS SourceId) AS source
                    ON target.ExternalId = source.ExternalId
                       AND target.SourceId = source.SourceId

                    WHEN MATCHED THEN
                        UPDATE SET
                            CompanyName = @Name,
                            CompanyShortName = @ShortName,
                            CompanyActiveStatus = @ActiveStatus,
                            UpdatedDateTime = GETDATE()

                    WHEN NOT MATCHED THEN
                        INSERT (ExternalId, CompanyName, CompanyShortName, SourceId, CompanyActiveStatus, InsertedDateTime, UpdatedDateTime)
                        VALUES (@ExternalId, @Name, @ShortName, @SourceId, @ActiveStatus, GETDATE(), GETDATE());", master))
                {
                    upsert.Parameters.Add("@ExternalId", SqlDbType.NVarChar, 50);
                    upsert.Parameters.Add("@Name", SqlDbType.NVarChar, 60);
                    upsert.Parameters.Add("@ShortName", SqlDbType.NVarChar, 50);
                    upsert.Parameters.Add("@SourceId", SqlDbType.Int);
                    upsert.Parameters.Add("@ActiveStatus", SqlDbType.Int);

                    while (await reader.ReadAsync())
                    {
                        string externalId = reader["CompId"]?.ToString()?.Trim();
                        string name = reader["CompName"]?.ToString()?.Trim();
                        if (string.IsNullOrEmpty(externalId)) continue;

                        upsert.Parameters["@ExternalId"].Value = externalId;
                        upsert.Parameters["@Name"].Value = name?.ToUpper() ?? "";
                        upsert.Parameters["@ShortName"].Value = GetCompanyShortName(sourceId).ToUpper();
                        upsert.Parameters["@SourceId"].Value = sourceId;
                        upsert.Parameters["@ActiveStatus"].Value = (int)ActiveStatus.Active;

                        await upsert.ExecuteNonQueryAsync();
                    }
                }
            }
        }

        // ============================================================
        // SYNC DEPARTMENT  →  Departments
        // ============================================================
        private async Task SyncDepartment(string sourceConn, string grievanceDBConn, int sourceId)
        {
            using (SqlConnection source = new SqlConnection(sourceConn))
            using (SqlConnection master = new SqlConnection(grievanceDBConn))
            {
                await source.OpenAsync();
                await master.OpenAsync();

                using (SqlCommand cmd = new SqlCommand("SELECT DeptId, DeptName FROM dbo.tblDept", source))
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                using (SqlCommand upsert = new SqlCommand(@"
                    MERGE Departments AS target
                    USING (SELECT @ExternalId AS ExternalId, @SourceId AS SourceId) AS source
                    ON target.ExternalId = source.ExternalId
                       AND target.SourceId = source.SourceId

                    WHEN MATCHED THEN
                        UPDATE SET
                            Name = @Name,
                            ActiveStatus = @ActiveStatus,
                            UpdatedDateTime = GETDATE()

                    WHEN NOT MATCHED THEN
                        INSERT (ExternalId, Name, SourceId, ActiveStatus, InsertedDateTime, UpdatedDateTime)
                        VALUES (@ExternalId, @Name, @SourceId, @ActiveStatus, GETDATE(), GETDATE());", master))
                {
                    upsert.Parameters.Add("@ExternalId", SqlDbType.NVarChar, 50);
                    upsert.Parameters.Add("@Name", SqlDbType.NVarChar, 60);
                    upsert.Parameters.Add("@SourceId", SqlDbType.Int);
                    upsert.Parameters.Add("@ActiveStatus", SqlDbType.Int);

                    while (await reader.ReadAsync())
                    {
                        string externalId = reader["DeptId"]?.ToString()?.Trim();
                        string name = reader["DeptName"]?.ToString()?.Trim();
                        if (string.IsNullOrEmpty(externalId)) continue;

                        upsert.Parameters["@ExternalId"].Value = externalId;
                        upsert.Parameters["@Name"].Value = name?.ToUpper() ?? "";
                        upsert.Parameters["@SourceId"].Value = sourceId;
                        upsert.Parameters["@ActiveStatus"].Value = (int)ActiveStatus.Active;

                        await upsert.ExecuteNonQueryAsync();
                    }
                }
            }
        }

        // ============================================================
        // SYNC EMPLOYEE  →  EmployeeInformations
        // ============================================================
        private async Task SyncEmployee(string sourceConn, string grievanceDBConn, int sourceId)
        {
            using (SqlConnection source = new SqlConnection(sourceConn))
            using (SqlConnection master = new SqlConnection(grievanceDBConn))
            {
                await source.OpenAsync();
                await master.OpenAsync();

                // 1. Lookup: source CompId → target Company.Id
                var companyMap = new Dictionary<int, int>();
                using (var mapCmd = new SqlCommand(
                    "SELECT CASE WHEN ISNUMERIC(ExternalId) = 1 THEN CAST(ExternalId AS INT) END, Id FROM Companies WHERE SourceId = @sid", master))
                {
                    mapCmd.Parameters.AddWithValue("@sid", sourceId);
                    using (var r = await mapCmd.ExecuteReaderAsync())
                        while (await r.ReadAsync())
                            if (r[0] != DBNull.Value) companyMap[(int)r[0]] = (int)r[1];
                }

                // 2. Lookup: source DeptId → target Department.Id
                var deptMap = new Dictionary<int, int>();
                using (var mapCmd = new SqlCommand(
                    "SELECT CASE WHEN ISNUMERIC(ExternalId) = 1 THEN CAST(ExternalId AS INT) END, Id FROM Departments WHERE SourceId = @sid", master))
                {
                    mapCmd.Parameters.AddWithValue("@sid", sourceId);
                    using (var r = await mapCmd.ExecuteReaderAsync())
                        while (await r.ReadAsync())
                            if (r[0] != DBNull.Value) deptMap[(int)r[0]] = (int)r[1];
                }

                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT
                        e.AutoID, e.EmpId, e.EmpName,
                        e.CompId, c.CompName AS Company,
                        e.DeptId, d.DeptName AS Department,
                        e.Jdate, e.Religion, e.MF AS Gender,
                        e.EmpED AS ActiveStatus
                    FROM tblEmployee e
                    LEFT JOIN tblComp c ON c.CompId = e.CompId
                    LEFT JOIN tblDept d ON d.DeptId = e.DeptId
                    WHERE e.QuitDate > '2024-12-31 00:00:00.000' OR e.QuitDate IS NULL
                ", source))
                using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                using (SqlCommand upsert = new SqlCommand(@"
                    MERGE EmployeeInformations AS target
                    USING (SELECT @EmployeeId AS EmployeeId, @SourceId AS SourceId) AS source
                    ON target.EmployeeId = source.EmployeeId
                       AND target.SourceId = source.SourceId

                    WHEN MATCHED THEN
                        UPDATE SET
                            Name = @Name,
                            Gender = @Gender,
                            Religion = @Religion,
                            JD = @JD,
                            ActiveStatus = @ActiveStatus,
                            CompanyId = @CompanyId,
                            DepartmentId = @DepartmentId,
                            CompanyName = @CompanyName,
                            DepartmentName = @DepartmentName,
                            ExternalId = @ExternalId,
                            ExternalCompanyId = @ExternalCompanyId,
                            ExternalDepartmentId = @ExternalDepartmentId,
                            UpdatedDateTime = GETDATE()

                    WHEN NOT MATCHED THEN
                        INSERT (
                            ExternalId, EmployeeId, SourceId, Name,
                            Gender, Religion, JD, ActiveStatus,
                            CompanyId, DepartmentId,
                            LocationId, DesignationId, ContactNo,
                            CompanyName, DepartmentName,
                            ExternalCompanyId, ExternalDepartmentId,
                            InsertedDateTime, UpdatedDateTime
                        )
                        VALUES (
                            @ExternalId, @EmployeeId, @SourceId, @Name,
                            @Gender, @Religion, @JD, @ActiveStatus,
                            @CompanyId, @DepartmentId,
                            @LocationId, @DesignationId, @ContactNo,
                            @CompanyName, @DepartmentName,
                            @ExternalCompanyId, @ExternalDepartmentId,
                            GETDATE(), GETDATE()
                        );", master))
                {
                    upsert.Parameters.Add("@ExternalId", SqlDbType.Int);
                    upsert.Parameters.Add("@SourceId", SqlDbType.Int);
                    upsert.Parameters.Add("@EmployeeId", SqlDbType.NVarChar, 10);
                    upsert.Parameters.Add("@Name", SqlDbType.NVarChar, 50);
                    upsert.Parameters.Add("@Gender", SqlDbType.NVarChar, 8);
                    upsert.Parameters.Add("@Religion", SqlDbType.NVarChar, 15);
                    upsert.Parameters.Add("@JD", SqlDbType.DateTime);
                    upsert.Parameters.Add("@ActiveStatus", SqlDbType.Int);
                    upsert.Parameters.Add("@CompanyId", SqlDbType.Int);
                    upsert.Parameters.Add("@DepartmentId", SqlDbType.Int);
                    upsert.Parameters.Add("@LocationId", SqlDbType.Int);
                    upsert.Parameters.Add("@DesignationId", SqlDbType.Int);
                    upsert.Parameters.Add("@ContactNo", SqlDbType.NVarChar, 20);
                    upsert.Parameters.Add("@CompanyName", SqlDbType.NVarChar, 200);
                    upsert.Parameters.Add("@DepartmentName", SqlDbType.NVarChar, 200);
                    upsert.Parameters.Add("@ExternalCompanyId", SqlDbType.Int);
                    upsert.Parameters.Add("@ExternalDepartmentId", SqlDbType.Int);

                    while (await reader.ReadAsync())
                    {
                        if (reader["AutoID"] == DBNull.Value) continue;

                        string empId = reader["EmpId"]?.ToString()?.Trim().ToUpper();
                        if (string.IsNullOrEmpty(empId)) continue;

                        int srcCompId = reader["CompId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CompId"]);
                        int srcDeptId = reader["DeptId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["DeptId"]);

                        // 👇 Use mapped target Id; fallback to DefaultLocationId-adjacent value if missing
                        int targetCompanyId = companyMap.TryGetValue(srcCompId, out var cid) ? cid : DefaultCompanyId;
                        int targetDeptId = deptMap.TryGetValue(srcDeptId, out var did) ? did : DefaultDepartmentId;

                        upsert.Parameters["@ExternalId"].Value = Convert.ToInt32(reader["AutoID"]);
                        upsert.Parameters["@EmployeeId"].Value = empId;
                        upsert.Parameters["@SourceId"].Value = sourceId;
                        upsert.Parameters["@Name"].Value = reader["EmpName"]?.ToString()?.Trim() ?? "";
                        upsert.Parameters["@Gender"].Value = reader["Gender"]?.ToString()?.Trim() ?? "";
                        upsert.Parameters["@Religion"].Value = reader["Religion"]?.ToString()?.Trim() ?? "";
                        upsert.Parameters["@JD"].Value = reader["Jdate"] == DBNull.Value
                            ? (object)DBNull.Value : Convert.ToDateTime(reader["Jdate"]);
                        upsert.Parameters["@ActiveStatus"].Value = reader["ActiveStatus"] == DBNull.Value
                            ? (int)ActiveStatus.Active : Convert.ToInt32(reader["ActiveStatus"]);

                        upsert.Parameters["@CompanyId"].Value = targetCompanyId;
                        upsert.Parameters["@DepartmentId"].Value = targetDeptId;
                        upsert.Parameters["@LocationId"].Value = DefaultLocationId;
                        upsert.Parameters["@DesignationId"].Value = DefaultDesignationId;
                        upsert.Parameters["@ContactNo"].Value = ""; // 👈 NOT NULL, so use empty string

                        upsert.Parameters["@CompanyName"].Value = reader["Company"]?.ToString()?.Trim() ?? "";
                        upsert.Parameters["@DepartmentName"].Value = reader["Department"]?.ToString()?.Trim() ?? "";
                        upsert.Parameters["@ExternalCompanyId"].Value = srcCompId;
                        upsert.Parameters["@ExternalDepartmentId"].Value = srcDeptId;

                        await upsert.ExecuteNonQueryAsync();
                    }
                }
            }
        }
    }
}