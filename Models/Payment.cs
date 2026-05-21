using System;
using System.Collections.Generic;

namespace CSFEnrollmentSystem.Models
{
    public class FeeItem
    {
        public int FeeTypeId { get; set; }
        public string FeeName { get; set; }
        public decimal Amount { get; set; }
    }

    public class Payment
    {
        public int PaymentId { get; set; }
        public int EnrollmentId { get; set; }
        public string OrNumber { get; set; }
        public string PaymentMethod { get; set; }
        public decimal AmountTendered { get; set; }
        public decimal TotalDue { get; set; }
        public decimal EscDeduction { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string CashierName { get; set; }
        public string PaymentStatus { get; set; }
        public List<FeeItem> Items { get; set; } = new List<FeeItem>();

        public decimal NetTotal => TotalDue - EscDeduction;
    }

    public class UniformOrder
    {
        public int UniformId { get; set; }
        public int EnrollmentId { get; set; }
        public int? IdSchedId { get; set; }
        public string UpperSize { get; set; }
        public string LowerSize { get; set; }
        public string PeSize { get; set; }
        public decimal? WaistInches { get; set; }
        public decimal? HeightCm { get; set; }
        public string TailorNotes { get; set; }
        public bool BooksClaimed { get; set; }
        public bool NotebooksIssued { get; set; }
        public bool LibraryCardIssued { get; set; }
    }

    public class IdPhotoSchedule
    {
        public int IdSchedId { get; set; }
        public DateTime SchedDate { get; set; }
        public TimeSpan TimeStart { get; set; }
        public TimeSpan TimeEnd { get; set; }
        public string Description { get; set; }
        public int TotalSlots { get; set; }
        public int SlotsTaken { get; set; }
        public int SlotsAvailable => TotalSlots - SlotsTaken;
        public bool IsFull => SlotsAvailable <= 0;
    }
}
