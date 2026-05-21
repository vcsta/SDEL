using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CSFEnrollmentSystem.Models;

namespace CSFEnrollmentSystem.DAL
{
    public static class PaymentDAL
    {
        public static List<FeeItem> GetDefaultFees()
        {
            var list = new List<FeeItem>();
            const string sql = "SELECT fee_type_id, fee_name, default_amount FROM fee_types WHERE is_active = 1";
            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            using (var rdr = cmd.ExecuteReader())
                while (rdr.Read())
                    list.Add(new FeeItem
                    {
                        FeeTypeId = rdr.GetInt32(rdr.GetOrdinal("fee_type_id")),
                        FeeName   = rdr.GetString(rdr.GetOrdinal("fee_name")),
                        Amount    = rdr.GetDecimal(rdr.GetOrdinal("default_amount"))
                    });
            return list;
        }

        public static int SavePayment(Payment p)
        {
            const string sql = @"
                INSERT INTO payments
                    (enrollment_id, or_number, payment_method, amount_tendered,
                     total_due, esc_deduction, payment_date, cashier_name, payment_status)
                OUTPUT INSERTED.payment_id
                VALUES
                    (@eid, @or, @pm, @amt, @tot, @esc, @date, @cash, @status)";

            using (var conn = DatabaseHelper.OpenConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@eid",    p.EnrollmentId);
                cmd.Parameters.AddWithValue("@or",     string.IsNullOrWhiteSpace(p.OrNumber)    ? (object)DBNull.Value : p.OrNumber);
                cmd.Parameters.AddWithValue("@pm",     p.PaymentMethod);
                cmd.Parameters.AddWithValue("@amt",    p.AmountTendered);
                cmd.Parameters.AddWithValue("@tot",    p.TotalDue);
                cmd.Parameters.AddWithValue("@esc",    p.EscDeduction);
                cmd.Parameters.AddWithValue("@date",   p.PaymentDate.HasValue ? (object)p.PaymentDate.Value.ToString("yyyy-MM-dd") : DBNull.Value);
                cmd.Parameters.AddWithValue("@cash",   string.IsNullOrWhiteSpace(p.CashierName) ? (object)DBNull.Value : p.CashierName);
                cmd.Parameters.AddWithValue("@status", p.PaymentStatus);
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
