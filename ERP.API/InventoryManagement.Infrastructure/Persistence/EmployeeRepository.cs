using Application.DataModel.Context;
using Base.Application.Extensions;
using Base.Application.Providers.Interfaces;
using Base.Domain.Entities.HRM;
using Base.Infrastructure.Repositories;
using InventoryManagement.Application.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Persistence;

public class EmployeeRepository(
    ApplicationDbContext dbContext,
    IAuthenticationContextProvider authenticationContextProvider,
    ApplicationDbContext applicationDbContext
) : BaseRepository<Employee>(dbContext), IEmployeeRepository
{
    public async Task<bool> BeAnExistingEmployee(string branchId, string employeeName)
    {
        return await applicationDbContext.Employees.AnyAsync(x =>
            x.BranchId == branchId &&
            x.EmployeeName == employeeName);
    }

    public async Task<Employee> CreateEmployee(Employee employee)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var employeeEntity = new Employee
        {
            BranchId = employee.BranchId,
            EmployeeName = employee.EmployeeName,
            EmployeeNameBangla = employee.EmployeeNameBangla,
            EmployeeShortName = employee.EmployeeShortName,
            EmployeeId = employee.EmployeeId,
            DepartmentId = employee.DepartmentId,
            DesignationId = employee.DesignationId,
            //TransactionHeadId = employee.TransactionHeadId,
            IndexNo = employee.IndexNo,
            SalaryCode = employee.SalaryCode,
            SalaryScale = employee.SalaryScale,
            BasicSalary = employee.BasicSalary,
            HouseRent = employee.HouseRent,
            MedicalAllowance = employee.MedicalAllowance,
            TransportAllowance = employee.TransportAllowance,
            ProvidentFund = employee.ProvidentFund,
            OthersAllowance = employee.OthersAllowance,
            AnnualIncrement = employee.AnnualIncrement,
            MonthlyWithdrawals = employee.MonthlyWithdrawals,
            BankAccount = employee.BankAccount,
            BankInformation = employee.BankInformation,
            JoiningDate = employee.JoiningDate,
            DOB = employee.DOB,
            PhoneNumber = employee.PhoneNumber,
            Email = employee.Email,
            NID = employee.NID,
            PassportNo = employee.PassportNo,
            TIN = employee.TIN,
            Nationality = employee.Nationality,
            Gender = employee.Gender,
            Religion = employee.Religion,
            BloodGroup = employee.BloodGroup,
            Serial = employee.Serial,
            FathersName = employee.FathersName,
            FathersNameBangla = employee.FathersNameBangla,
            FathersMobileNo = employee.FathersMobileNo,
            MothersName = employee.MothersName,
            MothersNameBangla = employee.MothersNameBangla,
            MothersMobileNo = employee.MothersMobileNo,
            SpouseName = employee.SpouseName,
            SpouseNameBangla = employee.SpouseNameBangla,
            SpouseMobileNo = employee.SpouseMobileNo,
            EmergencyContactName = employee.EmergencyContactName,
            EmergencyContactMobileNo = employee.EmergencyContactMobileNo,
            EmergencyContactAddress = employee.EmergencyContactAddress,
            PresentAddressLocation = employee.PresentAddressLocation,
            District = employee.District,
            Thana = employee.Thana,
            PO = employee.PO,
            PresentCountryName = employee.PresentCountryName,
            PresentAddress = employee.PresentAddress,
            PermanentAddressLocation = employee.PermanentAddressLocation,
            PermanentDistrict = employee.PermanentDistrict,
            PermanentThana = employee.PermanentThana,
            PermanentPO = employee.PermanentPO,
            CountryName = employee.CountryName,
            PermanentAddress = employee.PermanentAddress,
            IsActive = employee.IsActive,
            CreatedBy = authCtx.User.Id,
            CreatedDate = DateTime.UtcNow
        };

        await InsertAsync(employeeEntity);
        return employeeEntity;
    }

    public async Task<(long Count, Employee[] employees)> GetEmployees(string searchTerm, int pageIndex, int pageSize)
    {
        Expression<Func<Employee, bool>> filter = null;

        if (!searchTerm.IsNullOrBlank())
        {
            filter = x => x.EmployeeName.ToLower().Contains(searchTerm.ToLower());
        }

        var count = await CountAsync(filter);

        var dbset = _dbSet
                    .AsNoTracking()
                    .Include(i => i.Branch)
                    .Include(i => i.TransactionHead)
                    .Include(i => i.Department)
                    .Include(i => i.Designation)
                    .AsQueryable();

        var employees = await FilterAsync(
            predicate: filter,
            pageIndex: pageIndex,
            pageSize: pageSize,
            dbset: dbset
        );

        return (
            count,
            employees is not null
                ? employees.ToArray()
                : Array.Empty<Employee>()
        );
    }

    public async Task<Employee> UpdateEmployee(Employee employee)
    {
        var authCtx = authenticationContextProvider.GetAuthenticationContext();

        var employeeEntity = await applicationDbContext.Employees
            .FirstOrDefaultAsync(a => a.Id == employee.Id);

        if (employeeEntity != null)
        {
            employeeEntity.BranchId = employee.BranchId;
            employeeEntity.EmployeeName = employee.EmployeeName;
            employeeEntity.EmployeeNameBangla = employee.EmployeeNameBangla;
            employeeEntity.EmployeeShortName = employee.EmployeeShortName;
            employeeEntity.EmployeeId = employee.EmployeeId;
            employeeEntity.DepartmentId = employee.DepartmentId;
            employeeEntity.DesignationId = employee.DesignationId;
            //employeeEntity.TransactionHeadId = employee.TransactionHeadId;
            employeeEntity.IndexNo = employee.IndexNo;
            employeeEntity.SalaryCode = employee.SalaryCode;
            employeeEntity.SalaryScale = employee.SalaryScale;
            employeeEntity.BasicSalary = employee.BasicSalary;
            employeeEntity.HouseRent = employee.HouseRent;
            employeeEntity.MedicalAllowance = employee.MedicalAllowance;
            employeeEntity.TransportAllowance = employee.TransportAllowance;
            employeeEntity.ProvidentFund = employee.ProvidentFund;
            employeeEntity.OthersAllowance = employee.OthersAllowance;
            employeeEntity.AnnualIncrement = employee.AnnualIncrement;
            employeeEntity.MonthlyWithdrawals = employee.MonthlyWithdrawals;
            employeeEntity.BankAccount = employee.BankAccount;
            employeeEntity.BankInformation = employee.BankInformation;
            employeeEntity.JoiningDate = employee.JoiningDate;
            employeeEntity.DOB = employee.DOB;
            employeeEntity.PhoneNumber = employee.PhoneNumber;
            employeeEntity.Email = employee.Email;
            employeeEntity.NID = employee.NID;
            employeeEntity.PassportNo = employee.PassportNo;
            employeeEntity.TIN = employee.TIN;
            employeeEntity.Nationality = employee.Nationality;
            employeeEntity.Gender = employee.Gender;
            employeeEntity.Religion = employee.Religion;
            employeeEntity.BloodGroup = employee.BloodGroup;
            employeeEntity.Serial = employee.Serial;
            employeeEntity.FathersName = employee.FathersName;
            employeeEntity.FathersNameBangla = employee.FathersNameBangla;
            employeeEntity.FathersMobileNo = employee.FathersMobileNo;
            employeeEntity.MothersName = employee.MothersName;
            employeeEntity.MothersNameBangla = employee.MothersNameBangla;
            employeeEntity.MothersMobileNo = employee.MothersMobileNo;
            employeeEntity.SpouseName = employee.SpouseName;
            employeeEntity.SpouseNameBangla = employee.SpouseNameBangla;
            employeeEntity.SpouseMobileNo = employee.SpouseMobileNo;
            employeeEntity.EmergencyContactName = employee.EmergencyContactName;
            employeeEntity.EmergencyContactMobileNo = employee.EmergencyContactMobileNo;
            employeeEntity.EmergencyContactAddress = employee.EmergencyContactAddress;
            employeeEntity.PresentAddressLocation = employee.PresentAddressLocation;
            employeeEntity.District = employee.District;
            employeeEntity.Thana = employee.Thana;
            employeeEntity.PO = employee.PO;
            employeeEntity.PresentCountryName = employee.PresentCountryName;
            employeeEntity.PresentAddress = employee.PresentAddress;
            employeeEntity.PermanentAddressLocation = employee.PermanentAddressLocation;
            employeeEntity.PermanentDistrict = employee.PermanentDistrict;
            employeeEntity.PermanentThana = employee.PermanentThana;
            employeeEntity.PermanentPO = employee.PermanentPO;
            employeeEntity.CountryName = employee.CountryName;
            employeeEntity.PermanentAddress = employee.PermanentAddress;
            employeeEntity.IsActive = employee.IsActive;
            employeeEntity.ModifiedDate = DateTime.UtcNow;
            employeeEntity.ModifiedBy = authCtx.User?.Id;

            await UpdateAsync(employeeEntity);
            return employeeEntity;
        }

        return null;
    }
}
