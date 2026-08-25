using Base.Domain.Entities.Base;

namespace Base.Domain.Entities.Company;

public class Company : AuditableEntityBase
{
    public string? CompanyName { get; set; }
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? OptionalPhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? LogoPath { get; set; }
    public string? TaxId { get; set; }
}
