import { BaseSearchOption } from "@core/models/base-search-option";
import { BaseEntity } from "@core/models/baseEntity.model";

export class EmployeeSearchOption extends BaseSearchOption {
    constructor(sortField: string, sortOrder: 'asc' | 'desc') {
        super(sortField, sortOrder);
    }
}

export class Employee extends BaseEntity {
    // Basic Information
    BranchId: string = '';
    BranchName: string = '';
    EmployeeName: string = '';
    EmployeeNameBangla: string = '';
    EmployeeShortName: string = '';
    EmployeeId: string = '';
    
    // Department & Designation
    DepartmentId: string = '';
    DepartmentName: string = '';
    DesignationId: string = '';
    DesignationName: string = '';
    
    // Salary Related
    TransactionHeadId: string = '';
    TransactionHeadName: string = '';
    IndexNo: string = '';
    SalaryCode: string = '';
    SalaryScale: string = '';
    BasicSalary: number = 0;
    HouseRent: number = 0;
    MedicalAllowance: number = 0;
    TransportAllowance: number = 0;
    ProvidentFund: number = 0;
    OthersAllowance: number = 0;
    AnnualIncrement: number = 0;
    MonthlyWithdrawals: number = 0;
    
    // Bank Information
    BankAccount: string = '';
    BankInformation: string = '';
    
    // Dates
    JoiningDate: string = '';
    DOB: string = '';
    
    // Contact Information
    PhoneNumber: string = '';
    Email: string = '';
    
    // Identity Documents
    NID: string = '';
    PassportNo: string = '';
    TIN: string = '';
    
    // Personal Information
    Nationality: string = '';
    Gender: string = '';
    Religion: string = '';
    BloodGroup: string = '';
    Serial: string = '';
    
    // Family Information
    FathersName: string = '';
    FathersNameBangla: string = '';
    FathersMobileNo: string = '';
    MothersName: string = '';
    MothersNameBangla: string = '';
    MothersMobileNo: string = '';
    SpouseName: string = '';
    SpouseNameBangla: string = '';
    SpouseMobileNo: string = '';
    EmergencyContactName: string = '';
    EmergencyContactMobileNo: string = '';
    EmergencyContactAddress: string = '';
    
    // Present Address
    PresentAddressLocation: number = 1;
    District: string = '';
    Thana: string = '';
    PO: string = '';
    PresentCountryName: string = '';
    PresentAddress: string = '';
    
    // Permanent Address
    PermanentAddressLocation: number = 2;
    PermanentDistrict: string = '';
    PermanentThana: string = '';
    PermanentPO: string = '';
    CountryName: string = '';
    PermanentAddress: string = '';
    
    // Additional
    ProfileImageUrl: string = '';
    IsActive: boolean = false;

    constructor() {
        super();
    }
}