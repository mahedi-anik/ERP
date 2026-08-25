using Base.Domain.Entities.HRM;

namespace Application.DataModel.SeeDatas;

public static class SeedDataHRM
{
    public static List<Department> Departments
    {
        get
        {
            List<Department> Departments =
            [
                new Department()
                {
                    Id = Base.Shared.Constants.SeedDataConstants.Department,
                    DepartmentName = "Sales and Marketing",
                    CreatedBy = Base.Shared.Constants.SeedDataConstants.UserId_SuperAdmin,
                }
               ];
            return Departments;
        }
    }
    public static List<Designation> Designations
    {
        get
        {
            List<Designation> Designations =
            [
                new Designation()
                {
                    Id = Base.Shared.Constants.SeedDataConstants.Designation,
                    DepartmentId = Base.Shared.Constants.SeedDataConstants.Department,
                    DesignationName = "Sr. Sales Executive",
                    CreatedBy = Base.Shared.Constants.SeedDataConstants.UserId_SuperAdmin,
                }
               ];
            return Designations;
        }
    }

    public static List<Employee> Employees
    {
        get
        {
            List<Employee> Employees =
            [
                new Employee()
                {
                    Id = Base.Shared.Constants.SeedDataConstants.Employee,
                    BranchId = Base.Shared.Constants.SeedDataConstants.Branch,
                    DepartmentId = Base.Shared.Constants.SeedDataConstants.Department,
                    DesignationId = Base.Shared.Constants.SeedDataConstants.Designation,
                    EmployeeName = "Salesman One",
                    IsActive = true,
                    CreatedBy = Base.Shared.Constants.SeedDataConstants.UserId_SuperAdmin,
                },
                new Employee()
                {
                    Id = Base.Shared.Constants.SeedDataConstants.Employee_Two,
                    BranchId = Base.Shared.Constants.SeedDataConstants.Branch,
                    DepartmentId = Base.Shared.Constants.SeedDataConstants.Department,
                    DesignationId = Base.Shared.Constants.SeedDataConstants.Designation,
                    EmployeeName = "Salesman Two",
                    IsActive = true,
                    CreatedBy = Base.Shared.Constants.SeedDataConstants.UserId_SuperAdmin,
                }
                ];
            return Employees;
        }
    }

}
