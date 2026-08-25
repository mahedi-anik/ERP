using Base.Domain.Entities;
using Base.Shared.Enums;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace MasterData.Domain.Entities
{
    public class Student: AuditTrailBase
    {
        
        public string? StudentName { get; set; } 
        public string? StudentNameBangla { get; set; } 
        public string? StudentId { get; set; } 
        public string? BirthCertificate { get; set; } 
        public string? FathersName { get; set; } 
        public string? FathersNID { get; set; } 
        public string? FathersPhoneNumber { get; set; } 
        public string? MothersName { get; set; } 
        public string? MothersNID { get; set; }
        public string? MothersPhoneNumber { get; set; } 
        public string? ReferenceName { get; set; } 
        public string? ReferencePhoneNumber { get; set; } 
        public string? GuardianName { get; set; } 
        public string? GuardianPhoneNumber { get; set; } 
        public DateTime?  DOB { get; set; }
        public string? Gender { get; set; } 
        public string? BloodGroup { get; set; } 
        public string? Religion { get; set; } 
        public string? SMSStatus { get; set; } 
        public string? SMSPhoneNumber { get; set; } 
        public string? Email { get; set; } 
        public int? ClassId { get; set; }
        public int? SectionId { get; set; }
        public int? ShiftId { get; set; }
        public int? GroupId { get; set; }
        public int? CategoryId { get; set; }
        public DateTime? RegistrationDate { get; set; }
        public string? RollNumber { get; set; } 
        public int? SessionId { get; set; }
        public string? PresentAddress { get; set; } 
        public string? PermanentAddress { get; set; } 
        public string? ProfileImageId { get; set; } 

        //public Address[] Addresses { get; set; } = new Address[] { };

        public StudentStatusEnum StudentStatus { get; set; }
    }
}
