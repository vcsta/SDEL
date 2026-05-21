using System;
using System.Data.SqlClient;
using CSFEnrollmentSystem.Models;

namespace CSFEnrollmentSystem.DAL
{
    public static class UniformDAL
    {
        public static void SaveUniformOrder(UniformOrder o)
        {
            // Check if record exists
            const string checkSql = "SELECT COUNT(1) FROM uniform_orders WHERE enrollment_id = @eid";
            const string insertSql = @"
                INSERT INTO uniform_orders
                    (enrollment_id, id_sched_id, upper_size, lower_size, pe_size,
                     waist_inches, height_cm, tailor_notes,
                     books_claimed, notebooks_issued, library_card_issued)
                VALUES
                    (@eid, @sid, @up, @lo, @pe,
                     @waist, @height, @notes,
                     @books, @nb, @lib)";
            const string updateSql = @"
                UPDATE uniform_orders SET
                    id_sched_id = @sid, upper_size = @up, lower_size = @lo, pe_size = @pe,
                    waist_inches = @waist, height_cm = @height, tailor_notes = @notes,
                    books_claimed = @books, notebooks_issued = @nb, library_card_issued = @lib
                WHERE enrollment_id = @eid";

            using (var conn = DatabaseHelper.OpenConnection())
            {
                int count;
                using (var checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@eid", o.EnrollmentId);
                    count = (int)checkCmd.ExecuteScalar();
                }

                string sql = count > 0 ? updateSql : insertSql;
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@eid",    o.EnrollmentId);
                    cmd.Parameters.AddWithValue("@sid",    o.IdSchedId.HasValue ? (object)o.IdSchedId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@up",     o.UpperSize ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@lo",     o.LowerSize ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@pe",     o.PeSize    ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@waist",  o.WaistInches.HasValue ? (object)o.WaistInches.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@height", o.HeightCm.HasValue    ? (object)o.HeightCm.Value    : DBNull.Value);
                    cmd.Parameters.AddWithValue("@notes",  string.IsNullOrWhiteSpace(o.TailorNotes) ? (object)DBNull.Value : o.TailorNotes);
                    cmd.Parameters.AddWithValue("@books",  o.BooksClaimed      ? 1 : 0);
                    cmd.Parameters.AddWithValue("@nb",     o.NotebooksIssued   ? 1 : 0);
                    cmd.Parameters.AddWithValue("@lib",    o.LibraryCardIssued ? 1 : 0);
                    cmd.ExecuteNonQuery();
                }

                // Decrement slot count
                if (o.IdSchedId.HasValue)
                {
                    const string slotSql = @"
                        UPDATE id_photo_schedules
                        SET slots_taken = CASE WHEN slots_taken + 1 <= total_slots
                                               THEN slots_taken + 1
                                               ELSE total_slots END
                        WHERE id_sched_id = @sid";
                    using (var slotCmd = new SqlCommand(slotSql, conn))
                    {
                        slotCmd.Parameters.AddWithValue("@sid", o.IdSchedId.Value);
                        slotCmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
