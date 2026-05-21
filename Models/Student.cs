using System;

namespace CSFEnrollmentSystem.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public int? UserId { get; set; }
        public string LRN { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string HomeAddress { get; set; }
        public string GuardianName { get; set; }
        public string ContactNumber { get; set; }
        public string EmailAddress { get; set; }
        public string StudentType { get; set; }
        public string PreviousSchool { get; set; }
        public string LastYearLevel { get; set; }
        public string PhotoPath { get; set; }

        public string FullName => $"{LastName}, {FirstName} {MiddleName}".Trim();
        public string Initials
        {
            get
            {
                string f = FirstName?.Length > 0 ? FirstName[0].ToString() : "";
                string l = LastName?.Length > 0 ? LastName[0].ToString() : "";
                return (f + l).ToUpper();
            }
        }
    }
}
