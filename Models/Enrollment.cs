using System;

namespace CSFEnrollmentSystem.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int SyId { get; set; }
        public string GradeLevel { get; set; }
        public string Strand { get; set; }
        public string Section { get; set; }
        public string EnrollmentType { get; set; }
        public int CurrentStep { get; set; }  // 1-5
        public string Status { get; set; }
        public DateTime SubmittedAt { get; set; }

        // Joined fields
        public string StudentFullName { get; set; }
        public string SchoolYear { get; set; }
    }

    public class RequirementItem
    {
        public int ReqTypeId { get; set; }
        public string ReqCode { get; set; }
        public string ReqName { get; set; }
        public string Description { get; set; }
        public bool IsRequired { get; set; }
        public bool IsSubmitted { get; set; }
        public string DateSubmitted { get; set; }
        public string ReceivedBy { get; set; }
    }
}
