using Base.Domain.Entities.Accounting;
using Base.Domain.Entities.Base;
using Base.Domain.Entities.Company;
using Base.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Base.Domain.Entities.HRM;

public class Employee : AuditableEntityBase
{
    public string? BranchId { get; set; }
    [ForeignKey(nameof(BranchId))]
    public virtual Branch Branch { get; set; }
    public string? EmployeeName { get; set; }
    public string? EmployeeNameBangla { get; set; }
    public string? EmployeeShortName { get; set; }
    public string? EmployeeId { get; set; }
    public string? DepartmentId { get; set; }
    [ForeignKey(nameof(DepartmentId))]
    public virtual Department? Department { get; set; }
    public string? DesignationId { get; set; }
    [ForeignKey(nameof(DesignationId))]
    public virtual Designation? Designation { get; set; }
    public string? TransactionHeadId { get; set; }
    [ForeignKey(nameof(TransactionHeadId))]
    public virtual TransactionHead? TransactionHead { get; set; }
    public string? IndexNo { get; set; }
    public string? SalaryCode { get; set; }
    public string? SalaryScale { get; set; }
    public float? BasicSalary { get; set; }
    public float? HouseRent { get; set; }
    public float? MedicalAllowance { get; set; }
    public float? TransportAllowance { get; set; }
    public float? ProvidentFund { get; set; }
    public float? OthersAllowance { get; set; }
    public float? AnnualIncrement { get; set; }
    public float? MonthlyWithdrawals { get; set; }
    public string? BankAccount { get; set; }
    public string? BankInformation { get; set; }
    public DateTime? JoiningDate { get; set; }
    public DateTime? DOB { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? NID { get; set; }
    public string? PassportNo { get; set; }
    public string? TIN { get; set; }
    public string? Nationality { get; set; }
    public string? Gender { get; set; }
    public string? Religion { get; set; }
    public string? BloodGroup { get; set; }
    public string? Serial { get; set; }
    public string? FathersName { get; set; }
    public string? FathersNameBangla { get; set; }
    public string? FathersMobileNo { get; set; }
    public string? MothersName { get; set; }
    public string? MothersNameBangla { get; set; }
    public string? MothersMobileNo { get; set; }
    public string? SpouseName { get; set; }
    public string? SpouseNameBangla { get; set; }
    public string? SpouseMobileNo { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyContactMobileNo { get; set; }
    public string? EmergencyContactAddress { get; set; }
    public presentAddressLocationTypeEnum PresentAddressLocation { get; set; }
    public string? District { get; set; }
    public string? Thana { get; set; }
    public string? PO { get; set; }
    public string? PresentCountryName { get; set; }
    public string? PresentAddress { get; set; }
    public permanentAddressLocationTypeEnum PermanentAddressLocation { get; set; }
    public string? PermanentDistrict { get; set; }
    public string? PermanentThana { get; set; }
    public string? PermanentPO { get; set; }
    public string? CountryName { get; set; }
    public string? PermanentAddress { get; set; }
    public string? ProfileImageUrl { get; set; }
}
