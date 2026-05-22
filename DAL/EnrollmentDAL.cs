using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CSFEnrollmentSystem.Models;

namespace CSFEnrollmentSystem.DAL
{
    public static class EnrollmentDAL
    {
        // ── Enrollment CRUD ──────────────────────────────────────────────

        public static int CreateEnrollment(Enrollment e)
        {
            const string sql = @"
                INSERT INTO enrollments
                    (student_id, sy_id, grade_level, strand, enrollment_type, status)
                OUTPUT INSERTED.enrollment_id
                VALUES (@sid, @sy, @gl, @str, @etype, 'Pending')";

            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@sid",   e.StudentId);
                cmd.Parameters.AddWithValue("@sy",    e.SyId);
                cmd.Parameters.AddWithValue("@gl",    e.GradeLevel);
                cmd.Parameters.AddWithValue("@str",   string.IsNullOrWhiteSpace(e.Strand) ? (object)DBNull.Value : e.Strand);
                cmd.Parameters.AddWithValue("@etype", e.EnrollmentType);
                int id = (int)cmd.ExecuteScalar();

                InitRequirements(id, conn);
                return id;
            }
        }

        public static void UpdateEnrollmentStep(int enrollmentId, int step, string status)
        {
            const string sql = @"
                UPDATE enrollments
                SET current_step = @step, status = @status, updated_at = GETDATE()
                WHERE enrollment_id = @id;

                IF COL_LENGTH('students', 'enrollment_status') IS NOT NULL
                BEGIN
                    UPDATE s
                    SET enrollment_status =
                        CASE WHEN @status = 'Enrolled' THEN 'Enrolled'
                             WHEN @status = 'Rejected' THEN 'Not Enrolled'
                             ELSE ISNULL(s.enrollment_status, 'Not Enrolled')
                        END
                    FROM students s
                    JOIN enrollments e ON e.student_id = s.student_id
                    WHERE e.enrollment_id = @id;
                END";

            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@step",   step);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id",     enrollmentId);
                cmd.ExecuteNonQuery();
            }
        }

        public static void AssignSection(int enrollmentId, string section)
        {
            const string sql = @"
                UPDATE enrollments SET section = @sec, updated_at = GETDATE() WHERE enrollment_id = @id;

                IF COL_LENGTH('students', 'class_section') IS NOT NULL
                BEGIN
                    UPDATE s
                    SET class_section = @sec
                    FROM students s
                    JOIN enrollments e ON e.student_id = s.student_id
                    WHERE e.enrollment_id = @id;
                END";
            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@sec", string.IsNullOrWhiteSpace(section) ? (object)DBNull.Value : section);
                cmd.Parameters.AddWithValue("@id",  enrollmentId);
                cmd.ExecuteNonQuery();
            }
        }

        public static Enrollment GetEnrollmentByStudentId(int studentId)
        {
            const string sql = @"
                SELECT TOP 1 e.*, sy.sy_label,
                       (s.last_name + ', ' + s.first_name) AS student_full_name
                FROM   enrollments e
                JOIN   school_years sy ON sy.sy_id = e.sy_id
                JOIN   students s ON s.student_id = e.student_id
                WHERE  e.student_id = @sid AND sy.is_current = 1
                ORDER  BY e.enrollment_id DESC";

            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@sid", studentId);
                using (var rdr = cmd.ExecuteReader())
                    return rdr.Read() ? MapEnrollment(rdr) : null;
            }
        }

        public static List<Enrollment> GetAllEnrollments()
        {
            var list = new List<Enrollment>();
            const string sql = @"
                SELECT e.*, sy.sy_label,
                       (s.last_name + ', ' + s.first_name) AS student_full_name
                FROM   enrollments e
                JOIN   school_years sy ON sy.sy_id = e.sy_id
                JOIN   students s ON s.student_id = e.student_id
                ORDER  BY e.enrollment_id DESC";

            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var rdr = cmd.ExecuteReader())
                while (rdr.Read())
                    list.Add(MapEnrollment(rdr));
            return list;
        }

        // ── Requirements ─────────────────────────────────────────────────

        private static void InitRequirements(int enrollmentId, SqlConnection conn)
        {
            const string sql = @"
                INSERT INTO enrollment_requirements (enrollment_id, req_type_id)
                SELECT @eid, req_type_id FROM requirement_types";
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@eid", enrollmentId);
                cmd.ExecuteNonQuery();
            }
        }

        public static List<RequirementItem> GetRequirements(int enrollmentId)
        {
            var list = new List<RequirementItem>();
            const string sql = @"
                SELECT rt.req_type_id, rt.req_code, rt.req_name, rt.req_description,
                       rt.is_required, er.is_submitted, er.date_submitted, er.received_by
                FROM   enrollment_requirements er
                JOIN   requirement_types rt ON rt.req_type_id = er.req_type_id
                WHERE  er.enrollment_id = @eid
                ORDER  BY rt.req_code";

            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@eid", enrollmentId);
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        list.Add(new RequirementItem
                        {
                            ReqTypeId    = rdr.GetInt32(rdr.GetOrdinal("req_type_id")),
                            ReqCode      = rdr.GetString(rdr.GetOrdinal("req_code")),
                            ReqName      = rdr.GetString(rdr.GetOrdinal("req_name")),
                            Description  = rdr.IsDBNull(rdr.GetOrdinal("req_description")) ? "" : rdr.GetString(rdr.GetOrdinal("req_description")),
                            IsRequired   = rdr.GetBoolean(rdr.GetOrdinal("is_required")),
                            IsSubmitted  = rdr.GetBoolean(rdr.GetOrdinal("is_submitted")),
                            DateSubmitted= rdr.IsDBNull(rdr.GetOrdinal("date_submitted")) ? "" : rdr.GetDateTime(rdr.GetOrdinal("date_submitted")).ToShortDateString(),
                            ReceivedBy   = rdr.IsDBNull(rdr.GetOrdinal("received_by")) ? "" : rdr.GetString(rdr.GetOrdinal("received_by"))
                        });
                    }
                }
            }
            return list;
        }

        public static void UpdateRequirement(int enrollmentId, int reqTypeId, bool isSubmitted, string receivedBy)
        {
            const string sql = @"
                UPDATE enrollment_requirements
                SET is_submitted = @sub,
                    date_submitted = CASE WHEN @sub = 1 THEN CAST(GETDATE() AS DATE) ELSE NULL END,
                    received_by = @recv
                WHERE enrollment_id = @eid AND req_type_id = @rtid";

            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@sub",  isSubmitted ? 1 : 0);
                cmd.Parameters.AddWithValue("@recv", string.IsNullOrWhiteSpace(receivedBy) ? (object)DBNull.Value : receivedBy);
                cmd.Parameters.AddWithValue("@eid",  enrollmentId);
                cmd.Parameters.AddWithValue("@rtid", reqTypeId);
                cmd.ExecuteNonQuery();
            }
        }

        // ── Testing ───────────────────────────────────────────────────────

        public static void SaveTestingResult(int enrollmentId, decimal reading, decimal math, decimal science, string status, string notes)
        {
            // Check if record exists first, then INSERT or UPDATE
            const string checkSql = "SELECT COUNT(1) FROM testing_results WHERE enrollment_id = @eid";
            const string insertSql = @"
                INSERT INTO testing_results
                    (enrollment_id, reading_score, math_score, science_score,
                     total_score, result_status, examiner_notes, tested_at)
                VALUES
                    (@eid, @r, @m, @s, (@r+@m+@s)/3, @st, @n, GETDATE())";
            const string updateSql = @"
                UPDATE testing_results SET
                    reading_score = @r, math_score = @m, science_score = @s,
                    total_score = (@r+@m+@s)/3, result_status = @st,
                    examiner_notes = @n, tested_at = GETDATE()
                WHERE enrollment_id = @eid";

            using (var conn = DatabaseHelper.OpenConnection())
            {
                int count;
                using (var checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@eid", enrollmentId);
                    count = (int)checkCmd.ExecuteScalar();
                }

                string sql = count > 0 ? updateSql : insertSql;
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@eid", enrollmentId);
                    cmd.Parameters.AddWithValue("@r",   reading);
                    cmd.Parameters.AddWithValue("@m",   math);
                    cmd.Parameters.AddWithValue("@s",   science);
                    cmd.Parameters.AddWithValue("@st",  status);
                    cmd.Parameters.AddWithValue("@n",   string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────

        private static Enrollment MapEnrollment(SqlDataReader r)
        {
            return new Enrollment
            {
                EnrollmentId    = r.GetInt32(r.GetOrdinal("enrollment_id")),
                StudentId       = r.GetInt32(r.GetOrdinal("student_id")),
                SyId            = r.GetInt32(r.GetOrdinal("sy_id")),
                GradeLevel      = r.GetString(r.GetOrdinal("grade_level")),
                Strand          = r.IsDBNull(r.GetOrdinal("strand"))  ? null : r.GetString(r.GetOrdinal("strand")),
                Section         = r.IsDBNull(r.GetOrdinal("section")) ? null : r.GetString(r.GetOrdinal("section")),
                EnrollmentType  = r.GetString(r.GetOrdinal("enrollment_type")),
                CurrentStep     = r.GetInt32(r.GetOrdinal("current_step")),
                Status          = r.GetString(r.GetOrdinal("status")),
                SubmittedAt     = r.GetDateTime(r.GetOrdinal("submitted_at")),
                StudentFullName = r.IsDBNull(r.GetOrdinal("student_full_name")) ? "" : r.GetString(r.GetOrdinal("student_full_name")),
                SchoolYear      = r.IsDBNull(r.GetOrdinal("sy_label")) ? "" : r.GetString(r.GetOrdinal("sy_label"))
            };
        }
    }
}
