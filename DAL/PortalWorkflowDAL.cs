using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CSFEnrollmentSystem.DAL
{
    public static class PortalWorkflowDAL
    {
        public static DataTable SearchApplications(string searchText, string statusFilter)
        {
            var table = new DataTable();
            const string sql = @"
                SELECT TOP 100
                    e.enrollment_id AS [Enrollment ID],
                    s.student_id AS [Student ID],
                    ISNULL(s.lrn, '') AS [LRN],
                    s.last_name + ', ' + s.first_name +
                        CASE WHEN NULLIF(s.middle_name, '') IS NULL THEN '' ELSE ' ' + LEFT(s.middle_name, 1) + '.' END AS [Student Name],
                    e.grade_level AS [Grade Level],
                    ISNULL(e.strand, '') AS [Strand],
                    ISNULL(e.section, '') AS [Section],
                    e.enrollment_type AS [Student Type],
                    e.status AS [Status],
                    CONVERT(VARCHAR(10), e.submitted_at, 101) AS [Submitted],
                    s.guardian_name AS [Guardian],
                    s.contact_number AS [Contact No.]
                FROM enrollments e
                JOIN students s ON s.student_id = e.student_id
                WHERE
                    (@status = 'All' OR e.status = @status)
                    AND
                    (
                        @q = ''
                        OR CONVERT(VARCHAR(20), e.enrollment_id) = @q
                        OR CONVERT(VARCHAR(20), s.student_id) = @q
                        OR ISNULL(s.lrn, '') LIKE '%' + @q + '%'
                        OR s.last_name LIKE '%' + @q + '%'
                        OR s.first_name LIKE '%' + @q + '%'
                    )
                ORDER BY e.updated_at DESC, e.enrollment_id DESC";

            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@q", (searchText ?? "").Trim());
                cmd.Parameters.AddWithValue("@status", string.IsNullOrWhiteSpace(statusFilter) ? "All" : statusFilter);
                adapter.Fill(table);
            }
            return table;
        }

        public static DataRow GetApplicationByKey(string key)
        {
            var table = new DataTable();
            const string sql = @"
                SELECT TOP 1
                    e.enrollment_id,
                    e.student_id,
                    e.grade_level,
                    e.strand,
                    e.section,
                    e.enrollment_type,
                    e.status,
                    sy.sy_label,
                    s.lrn,
                    s.last_name,
                    s.first_name,
                    s.middle_name,
                    s.date_of_birth,
                    s.gender,
                    s.home_address,
                    s.guardian_name,
                    s.contact_number,
                    s.email_address,
                    s.previous_school,
                    s.last_year_level
                FROM enrollments e
                JOIN students s ON s.student_id = e.student_id
                JOIN school_years sy ON sy.sy_id = e.sy_id
                WHERE
                    CONVERT(VARCHAR(20), e.enrollment_id) = @key
                    OR CONVERT(VARCHAR(20), s.student_id) = @key
                    OR ISNULL(s.lrn, '') = @key
                ORDER BY e.enrollment_id DESC";

            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@key", (key ?? "").Trim());
                adapter.Fill(table);
            }

            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        public static void SaveRegistration(int enrollmentId, string section)
        {
            EnrollmentDAL.AssignSection(enrollmentId, section);
            EnrollmentDAL.UpdateEnrollmentStep(enrollmentId, 4, "For Payment");
        }

        public static void MarkPhysicalExamResult(int enrollmentId, bool passed)
        {
            EnrollmentDAL.UpdateEnrollmentStep(enrollmentId, passed ? 3 : 2, passed ? "For Requirements" : "Rejected");
        }

        public static void VerifyRequirements(int enrollmentId, string registrarName)
        {
            const string sql = @"
                UPDATE er
                SET is_submitted = 1,
                    date_submitted = CAST(GETDATE() AS DATE),
                    received_by = @registrar
                FROM enrollment_requirements er
                JOIN requirement_types rt ON rt.req_type_id = er.req_type_id
                WHERE er.enrollment_id = @id
                  AND rt.is_required = 1";

            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", enrollmentId);
                cmd.Parameters.AddWithValue("@registrar", string.IsNullOrWhiteSpace(registrarName) ? (object)DBNull.Value : registrarName.Trim());
                cmd.ExecuteNonQuery();
            }

            EnrollmentDAL.UpdateEnrollmentStep(enrollmentId, 4, "For Payment");
        }

        public static DataTable GetRequirementChecklist(int enrollmentId)
        {
            var table = new DataTable();
            const string sql = @"
                SELECT
                    rt.req_type_id,
                    rt.req_code,
                    rt.req_name,
                    ISNULL(rt.req_description, '') AS req_description,
                    rt.is_required,
                    rt.applies_to,
                    er.is_submitted,
                    e.enrollment_type
                FROM enrollment_requirements er
                JOIN requirement_types rt ON rt.req_type_id = er.req_type_id
                JOIN enrollments e ON e.enrollment_id = er.enrollment_id
                WHERE er.enrollment_id = @id
                ORDER BY rt.req_code";

            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@id", enrollmentId);
                adapter.Fill(table);
            }
            return table;
        }

        public static bool VerifyRequirements(int enrollmentId, string registrarName, IEnumerable<int> submittedReqTypeIds)
        {
            using (var conn = DatabaseHelper.OpenConnection())
            {
                using (var clearCmd = new SqlCommand(@"
                    UPDATE enrollment_requirements
                    SET is_submitted = 0,
                        date_submitted = NULL,
                        received_by = NULL
                    WHERE enrollment_id = @id", conn))
                {
                    clearCmd.Parameters.AddWithValue("@id", enrollmentId);
                    clearCmd.ExecuteNonQuery();
                }

                foreach (int reqTypeId in submittedReqTypeIds)
                {
                    using (var cmd = new SqlCommand(@"
                        UPDATE enrollment_requirements
                        SET is_submitted = 1,
                            date_submitted = CAST(GETDATE() AS DATE),
                            received_by = @registrar
                        WHERE enrollment_id = @id AND req_type_id = @req", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", enrollmentId);
                        cmd.Parameters.AddWithValue("@req", reqTypeId);
                        cmd.Parameters.AddWithValue("@registrar", string.IsNullOrWhiteSpace(registrarName) ? (object)DBNull.Value : registrarName.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            bool complete = AreRequiredRequirementsSubmitted(enrollmentId);
            if (complete)
                EnrollmentDAL.UpdateEnrollmentStep(enrollmentId, 4, "For Payment");

            return complete;
        }

        public static bool AreRequiredRequirementsSubmitted(int enrollmentId)
        {
            const string sql = @"
                SELECT COUNT(1)
                FROM enrollment_requirements er
                JOIN requirement_types rt ON rt.req_type_id = er.req_type_id
                JOIN enrollments e ON e.enrollment_id = er.enrollment_id
                WHERE er.enrollment_id = @id
                  AND
                  (
                      (e.enrollment_type = 'Old Student' AND rt.req_code = 'A')
                      OR
                      (e.enrollment_type <> 'Old Student' AND rt.is_required = 1)
                  )
                  AND er.is_submitted = 0";

            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", enrollmentId);
                return (int)cmd.ExecuteScalar() == 0;
            }
        }

        public static void FinalizeEnrollment(int enrollmentId, string section)
        {
            if (!string.IsNullOrWhiteSpace(section))
                EnrollmentDAL.AssignSection(enrollmentId, section.Trim());

            EnrollmentDAL.UpdateEnrollmentStep(enrollmentId, 5, "Enrolled");
        }
    }
}
