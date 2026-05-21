using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Data.SqlClient;
using CSFEnrollmentSystem.Models;

namespace CSFEnrollmentSystem.DAL
{
    public static class StudentDAL
    {
        // ── Authentication ───────────────────────────────────────────────

        public static User Login(string username, string password)
        {
            string hash = ComputeSha256(password);
            const string sql = @"
                SELECT TOP 1 user_id, username, full_name, role
                FROM   users
                WHERE  username = @u AND password = @p AND is_active = 1";

            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", hash);
                using (var rdr = cmd.ExecuteReader())
                {
                    if (!rdr.Read()) return null;
                    return new User
                    {
                        UserId   = rdr.GetInt32(rdr.GetOrdinal("user_id")),
                        Username = rdr.GetString(rdr.GetOrdinal("username")),
                        FullName = rdr.GetString(rdr.GetOrdinal("full_name")),
                        Role     = rdr.GetString(rdr.GetOrdinal("role"))
                    };
                }
            }
        }

        // ── Student CRUD ─────────────────────────────────────────────────

        public static int InsertStudent(Student s)
        {
            const string sql = @"
                INSERT INTO students
                    (lrn, last_name, first_name, middle_name, date_of_birth, gender,
                     home_address, guardian_name, contact_number, email_address,
                     student_type, previous_school, last_year_level)
                OUTPUT INSERTED.student_id
                VALUES
                    (@lrn, @ln, @fn, @mn, @dob, @gen,
                     @addr, @gname, @contact, @email,
                     @stype, @prev, @last)";

            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@lrn",     string.IsNullOrWhiteSpace(s.LRN) ? (object)DBNull.Value : s.LRN);
                cmd.Parameters.AddWithValue("@ln",      s.LastName);
                cmd.Parameters.AddWithValue("@fn",      s.FirstName);
                cmd.Parameters.AddWithValue("@mn",      string.IsNullOrWhiteSpace(s.MiddleName) ? (object)DBNull.Value : s.MiddleName);
                cmd.Parameters.AddWithValue("@dob",     s.DateOfBirth.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@gen",     s.Gender);
                cmd.Parameters.AddWithValue("@addr",    s.HomeAddress);
                cmd.Parameters.AddWithValue("@gname",   s.GuardianName);
                cmd.Parameters.AddWithValue("@contact", s.ContactNumber);
                cmd.Parameters.AddWithValue("@email",   string.IsNullOrWhiteSpace(s.EmailAddress) ? (object)DBNull.Value : s.EmailAddress);
                cmd.Parameters.AddWithValue("@stype",   s.StudentType);
                cmd.Parameters.AddWithValue("@prev",    string.IsNullOrWhiteSpace(s.PreviousSchool) ? (object)DBNull.Value : s.PreviousSchool);
                cmd.Parameters.AddWithValue("@last",    string.IsNullOrWhiteSpace(s.LastYearLevel) ? (object)DBNull.Value : s.LastYearLevel);
                return (int)cmd.ExecuteScalar();
            }
        }

        public static void UpdateStudent(Student s)
        {
            const string sql = @"
                UPDATE students SET
                    lrn = @lrn, last_name = @ln, first_name = @fn,
                    middle_name = @mn, date_of_birth = @dob, gender = @gen,
                    home_address = @addr, guardian_name = @gname,
                    contact_number = @contact, email_address = @email,
                    student_type = @stype, previous_school = @prev,
                    last_year_level = @last
                WHERE student_id = @id";

            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id",      s.StudentId);
                cmd.Parameters.AddWithValue("@lrn",     string.IsNullOrWhiteSpace(s.LRN) ? (object)DBNull.Value : s.LRN);
                cmd.Parameters.AddWithValue("@ln",      s.LastName);
                cmd.Parameters.AddWithValue("@fn",      s.FirstName);
                cmd.Parameters.AddWithValue("@mn",      string.IsNullOrWhiteSpace(s.MiddleName) ? (object)DBNull.Value : s.MiddleName);
                cmd.Parameters.AddWithValue("@dob",     s.DateOfBirth.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@gen",     s.Gender);
                cmd.Parameters.AddWithValue("@addr",    s.HomeAddress);
                cmd.Parameters.AddWithValue("@gname",   s.GuardianName);
                cmd.Parameters.AddWithValue("@contact", s.ContactNumber);
                cmd.Parameters.AddWithValue("@email",   string.IsNullOrWhiteSpace(s.EmailAddress) ? (object)DBNull.Value : s.EmailAddress);
                cmd.Parameters.AddWithValue("@stype",   s.StudentType);
                cmd.Parameters.AddWithValue("@prev",    string.IsNullOrWhiteSpace(s.PreviousSchool) ? (object)DBNull.Value : s.PreviousSchool);
                cmd.Parameters.AddWithValue("@last",    string.IsNullOrWhiteSpace(s.LastYearLevel) ? (object)DBNull.Value : s.LastYearLevel);
                cmd.ExecuteNonQuery();
            }
        }

        public static List<Student> GetAllStudents()
        {
            var list = new List<Student>();
            const string sql = "SELECT * FROM students ORDER BY last_name, first_name";
            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var rdr = cmd.ExecuteReader())
                while (rdr.Read())
                    list.Add(MapStudent(rdr));
            return list;
        }

        public static Student GetStudentById(int id)
        {
            const string sql = "SELECT TOP 1 * FROM students WHERE student_id = @id";
            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                using (var rdr = cmd.ExecuteReader())
                    return rdr.Read() ? MapStudent(rdr) : null;
            }
        }

        // ── Helpers ───────────────────────────────────────────────────────

        private static Student MapStudent(SqlDataReader r)
        {
            return new Student
            {
                StudentId      = r.GetInt32(r.GetOrdinal("student_id")),
                UserId         = r.IsDBNull(r.GetOrdinal("user_id"))         ? (int?)null : r.GetInt32(r.GetOrdinal("user_id")),
                LRN            = r.IsDBNull(r.GetOrdinal("lrn"))             ? null : r.GetString(r.GetOrdinal("lrn")),
                LastName       = r.GetString(r.GetOrdinal("last_name")),
                FirstName      = r.GetString(r.GetOrdinal("first_name")),
                MiddleName     = r.IsDBNull(r.GetOrdinal("middle_name"))     ? null : r.GetString(r.GetOrdinal("middle_name")),
                DateOfBirth    = r.GetDateTime(r.GetOrdinal("date_of_birth")),
                Gender         = r.GetString(r.GetOrdinal("gender")),
                HomeAddress    = r.GetString(r.GetOrdinal("home_address")),
                GuardianName   = r.GetString(r.GetOrdinal("guardian_name")),
                ContactNumber  = r.GetString(r.GetOrdinal("contact_number")),
                EmailAddress   = r.IsDBNull(r.GetOrdinal("email_address"))   ? null : r.GetString(r.GetOrdinal("email_address")),
                StudentType    = r.GetString(r.GetOrdinal("student_type")),
                PreviousSchool = r.IsDBNull(r.GetOrdinal("previous_school")) ? null : r.GetString(r.GetOrdinal("previous_school")),
                LastYearLevel  = r.IsDBNull(r.GetOrdinal("last_year_level")) ? null : r.GetString(r.GetOrdinal("last_year_level")),
                PhotoPath      = r.IsDBNull(r.GetOrdinal("photo_path"))      ? null : r.GetString(r.GetOrdinal("photo_path"))
            };
        }

        private static string ComputeSha256(string raw)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
                var sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
