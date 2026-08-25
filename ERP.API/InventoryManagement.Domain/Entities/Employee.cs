using Base.Domain.Entities;
using Base.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterData.Domain.Entities
{
    public class Employee: AuditTrailBase
    {
        public string? EmployeeName { get; set; } 
        public string? EmployeeShortName { get; set; }  
        public string? EmployeeId { get; set; }  
        public int? DesignationId { get; set; } 
        public string? IndexNo { get; set; }  
        public DateTime? DOB { get; set; } 
        public string? PhoneNumber { get; set; }  
        public string? Email { get; set; }  
        public int? ShiftId { get; set; } 
        public TimeOnly ClockIN { get; set; } 
        public TimeOnly ClockOut { get; set; }
        public string? Gender { get; set; }  
        public string? BloodGroup { get; set; }  
        public string? Religion { get; set; }  
        public int? GroupId { get; set; } 
        public DateTime JoiningDate { get; set; } 
        public string? Serial { get; set; }  
        public string? ProfileImageUrl { get; set; }  
        public EmployeeStatusEnum EmployeeStatus { get; set; }
    }
}
