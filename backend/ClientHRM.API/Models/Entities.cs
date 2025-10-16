// using System;

// namespace ClientHRM.API.Data
// {
//     public class EmployeeMaster
//     {
//         public Guid Id { get; set; }
//         public string EmployeeName { get; set; }
//         public string EmployeeID { get; set; }
//         public int EmployeeDesignationID { get; set; }
//         public string EmployeeLedgerID { get; set; }
//         public string EmployeeBranch { get; set; }
//         public int RecruitmentModel { get; set; }
//         public int EmployeeCategoryID { get; set; }
//         public string Country { get; set; }
//         public string City { get; set; }
//         public string WorkLocation { get; set; }
//         public string MobilePersonal { get; set; }
//         public string MobileEmergency { get; set; }
//         public string EmailPersonal { get; set; }
//         public string EmailOfficial { get; set; }
//         public int EmployeeFigurePrintId { get; set; }
//         public int ShiftID { get; set; }
//         public DateTime Registrationdate { get; set; }
//         public DateTime EmploymentDate { get; set; } // Fixed typo from EmployementDate
//         public int IsActive { get; set; }
//         public bool State { get; set; }
//         public DateTime CreatedDate { get; set; }
//         public DateTime? UpdatedDate { get; set; }
//     }

//     public class Termination
//     {
//         public Guid Id { get; set; }
//         public int EmployeeId { get; set; }
//         public string FullName { get; set; }
//         public DateTime TerminationDate { get; set; }
//         public string Reason { get; set; }
//         public DateTime LastWorkingDay { get; set; }
//         public string NoticePeriodServed { get; set; }
//         public decimal? SeverancePay { get; set; }
//         public decimal? UnusedLeaveBalance { get; set; }
//         public decimal? OutstandingDues { get; set; }
//         public string BenefitsTerminationDetails { get; set; }
//         public bool? RehireEligibility { get; set; }
//         public string TerminationLetterPath { get; set; }
//         public bool State { get; set; }
//         public DateTime CreatedDate { get; set; }
//         public DateTime? UpdatedDate { get; set; }
//     }

//     public class Recruitment
//     {
//         public Guid Id { get; set; }
//         public string FullName { get; set; }
//         public string JobTitle { get; set; }
//         public string Department { get; set; }
//         public DateTime StartDate { get; set; }
//         public decimal Salary { get; set; }
//         public string RecruitmentLetterPath { get; set; }
//         public DateTime? DateOfBirth { get; set; }
//         public string ContactInformation { get; set; }
//         public string EmploymentType { get; set; }
//         public string ProbationPeriod { get; set; }
//         public string ReportingManager { get; set; }
//         public string Qualifications { get; set; }
//         public string BankDetails { get; set; }
//         public string TaxId { get; set; }
//         public string EmergencyContact { get; set; }
//         public bool State { get; set; }
//         public DateTime CreatedDate { get; set; }
//         public DateTime? UpdatedDate { get; set; }
//     }

//     public class Overtime
//     {
//         public Guid Id { get; set; }
//         public int EmployeeId { get; set; }
//         public DateTime OvertimeDate { get; set; }
//         public decimal OvertimeHours { get; set; }
//         public decimal OvertimeRate { get; set; }
//         public string OvertimeType { get; set; }
//         public string ApprovalStatus { get; set; }
//         public decimal? TotalOvertimePay { get; set; }
//         public string AttachmentsPath { get; set; }
//         public bool State { get; set; }
//         public DateTime CreatedDate { get; set; }
//         public DateTime? UpdatedDate { get; set; }
//     }

//     public class OvertimeMaster
//     {
//         public Guid Id { get; set; }
//         public string Description { get; set; }
//         public string AttachmentsPath { get; set; }
//         public bool State { get; set; }
//         public DateTime CreatedDate { get; set; }
//         public DateTime? UpdatedDate { get; set; }
//     }

//     public class EmployeePromotionDemotion
//     {
//         public Guid Id { get; set; }
//         public string EmployeeID { get; set; }
//         public int FromDesignationID { get; set; }
//         public int ToDesignationID { get; set; }
//         public DateTime Date { get; set; }
//         public string PromotionLetterPath { get; set; }
//         public bool State { get; set; }
//         public DateTime CreatedDate { get; set; }
//         public DateTime? UpdatedDate { get; set; }
//     }

//     // public class SalaryComponentEarning
//     // {
//     //     public Guid Id { get; set; }
//     //     public string Description { get; set; }
//     //     public string TaxType { get; set; }
//     //     public int TaxablePartFormula { get; set; }
//     //     public int IsBasic { get; set; }
//     //     public string AttachmentsPath { get; set; }
//     //     public bool State { get; set; }
//     //     public DateTime CreatedDate { get; set; }
//     //     public DateTime? UpdatedDate { get; set; }
//     // }

//     public class SalaryComponentEarning
// {
//     public int id { get; set; }
//     public string descreption { get; set; }
//     public string TaxType { get; set; }
//     public int taxablePartFormula { get; set; }
//     public int isBasic { get; set; }
// }

//     public class SalaryComponentDeduction
//     {
//         public Guid Id { get; set; }
//         public string Description { get; set; }
//         public int IsIncomeTax { get; set; }
//         public int IsPension { get; set; }
//         public int IsProfessionalTax { get; set; }
//         public int IsBasic { get; set; }
//         public float BasicSalaryPercentage { get; set; }
//         public int IsManual { get; set; }
//         public int IsDeductionFromStaff { get; set; }
//         public string AttachmentsPath { get; set; }
//         public bool State { get; set; }
//         public DateTime CreatedDate { get; set; }
//         public DateTime? UpdatedDate { get; set; }
//     }

//     public class Bonus
//     {
//         public Guid Id { get; set; }
//         public int EmployeeId { get; set; }
//         public decimal BonusAmount { get; set; }
//         public string BonusReason { get; set; }
//         public string BonusLetterPath { get; set; }
//         public DateTime? BonusDate { get; set; }
//         public bool State { get; set; }
//         public DateTime CreatedDate { get; set; }
//         public DateTime? UpdatedDate { get; set; }
//     }

//     public class Penalty
//     {
//         public Guid Id { get; set; }
//         public int EmployeeId { get; set; }
//         public DateTime PenaltyDate { get; set; }
//         public decimal PenaltyAmount { get; set; }
//         public string Reason { get; set; }
//         public string PenaltyLetterPath { get; set; }
//         public string PenaltyType { get; set; }
//         public string PenaltyDuration { get; set; }
//         public string AppealStatus { get; set; }
//         public string SupportingEvidence { get; set; }
//         public bool State { get; set; }
//         public DateTime CreatedDate { get; set; }
//         public DateTime? UpdatedDate { get; set; }
//     }

//     public class WorkingDays
//     {
//         public Guid Id { get; set; }
//         public int EmployeeId { get; set; }
//         public string PayPeriod { get; set; }
//         public int DaysWorked { get; set; }
//         public int? TotalWorkingDays { get; set; }
//         public int? AbsentDays { get; set; }
//         public int? LeaveTaken { get; set; }
//         public int? HolidaysObserved { get; set; }
//         public string ShiftDetails { get; set; }
//         public int? RemoteWorkDays { get; set; }
//         public string AttachmentsPath { get; set; }
//         public bool State { get; set; }
//         public DateTime CreatedDate { get; set; }
//         public DateTime? UpdatedDate { get; set; }
//     }

//     public class Voucher
//     {
//         public int Id { get; set; }
//         public string Type { get; set; }
//         public string Status { get; set; }
//         public string Comments { get; set; }
//         public bool State { get; set; }
//         public DateTime CreatedDate { get; set; }
//         public DateTime? UpdatedDate { get; set; }
//     }

//     public class Employee
//     {
//         public Guid Id { get; set; }
//         public string EmployeeName { get; set; }
//         public string EmployeeID { get; set; }
//         public string Department { get; set; }
//         public bool State { get; set; }
//         public DateTime CreatedDate { get; set; }
//         public DateTime? UpdatedDate { get; set; }
//     }
// }

using System;

namespace ClientHRM.API.Data
{public class EmployeeMaster
    {
        public int Id { get; set; }
        public string EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public int EmployeeDesignationID { get; set; }
        public string EmployeeLedgerID { get; set; }
        public string EmployeeBranch { get; set; }
        public int? RecruitmentModeID { get; set; } // Nullable to allow NULL
        public int? EmployeeCategoryID { get; set; } // Nullable to allow NULL
        public string Country { get; set; }
        public string Region { get; set; }
        public string City { get; set; }
        public string Woreda { get; set; }
        public string HouseNo { get; set; }
        public string MobilePersonal { get; set; }
        public string MobileEmergency { get; set; }
        public int? employeeFingurePrintId { get; set; } // Nullable to allow NULL
        public int? shiftId { get; set; } // Nullable to allow NULL
        public DateTime registrationdate { get; set; }
        public DateTime employementdate { get; set; } // Note: typo in property name
        public int isActive { get; set; } // Kept as int since no NULLs in data
    }
public class Termination
{
public Guid Id { get; set; }
public int EmployeeId { get; set; }
public string FullName { get; set; }
public DateTime TerminationDate { get; set; }
public string Reason { get; set; }
public DateTime LastWorkingDay { get; set; }
public string NoticePeriodServed { get; set; }
public decimal? SeverancePay { get; set; }
public decimal? UnusedLeaveBalance { get; set; }
public decimal? OutstandingDues { get; set; }
public string BenefitsTerminationDetails { get; set; }
public bool? RehireEligibility { get; set; }
public string TerminationLetterPath { get; set; }
public bool State { get; set; }
public DateTime CreatedDate { get; set; }
public DateTime? UpdatedDate { get; set; }
}
public class Recruitment
{
public Guid Id { get; set; }
public string FullName { get; set; }
public string JobTitle { get; set; }
public string Department { get; set; }
public DateTime StartDate { get; set; }
public decimal Salary { get; set; }
public string RecruitmentLetterPath { get; set; }
public DateTime? DateOfBirth { get; set; }
public string ContactInformation { get; set; }
public string EmploymentType { get; set; }
public string ProbationPeriod { get; set; }
public string ReportingManager { get; set; }
public string Qualifications { get; set; }
public string BankDetails { get; set; }
public string TaxId { get; set; }
public string EmergencyContact { get; set; }
public bool State { get; set; }
public DateTime CreatedDate { get; set; }
public DateTime? UpdatedDate { get; set; }
}
public class Overtime
{
public Guid Id { get; set; }
public int EmployeeId { get; set; }
public DateTime OvertimeDate { get; set; }
public decimal OvertimeHours { get; set; }
public decimal OvertimeRate { get; set; }
public string OvertimeType { get; set; }
public string ApprovalStatus { get; set; }
public decimal? TotalOvertimePay { get; set; }
public string AttachmentsPath { get; set; }
public bool State { get; set; }
public DateTime CreatedDate { get; set; }
public DateTime? UpdatedDate { get; set; }
}
public class OvertimeMaster
{
public Guid Id { get; set; }
public string Description { get; set; }
public string AttachmentsPath { get; set; }
public bool State { get; set; }
public DateTime CreatedDate { get; set; }
public DateTime? UpdatedDate { get; set; }
}
public class EmployeePromotionDemotion
{
public Guid Id { get; set; }
public string EmployeeID { get; set; }
public int FromDesignationID { get; set; }
public int ToDesignationID { get; set; }
public DateTime Date { get; set; }
public string PromotionLetterPath { get; set; }
public bool State { get; set; }
public DateTime CreatedDate { get; set; }
public DateTime? UpdatedDate { get; set; }
}
public class SalaryComponentEarning
{
public int id { get; set; }
public string descreption { get; set; }
public string TaxType { get; set; }
public int taxablePartFormula { get; set; }
public int isBasic { get; set; }
}
public class SalaryComponentDeduction
{
public int Id { get; set; }
public string descreption { get; set; }
public int isIncomeTax { get; set; }
public int isPension { get; set; }
public int isComputed { get; set; }  // Replaced IsProfessionalTax and IsBasic with IsComputed to match DB
public float basicSalaryPercentage { get; set; }
public int isManual { get; set; }
public int isDeductionFromStaff { get; set; }
// Removed AttachmentsPath, State, CreatedDate, UpdatedDate to match DB screenshot (no such fields shown)
}
public class Bonus
{
public Guid Id { get; set; }
public int EmployeeId { get; set; }
public decimal BonusAmount { get; set; }
public string BonusReason { get; set; }
public string BonusLetterPath { get; set; }
public DateTime? BonusDate { get; set; }
public bool State { get; set; }
public DateTime CreatedDate { get; set; }
public DateTime? UpdatedDate { get; set; }
}
public class Penalty
{
public Guid Id { get; set; }
public int EmployeeId { get; set; }
public DateTime PenaltyDate { get; set; }
public decimal PenaltyAmount { get; set; }
public string Reason { get; set; }
public string PenaltyLetterPath { get; set; }
public string PenaltyType { get; set; }
public string PenaltyDuration { get; set; }
public string AppealStatus { get; set; }
public string SupportingEvidence { get; set; }
public bool State { get; set; }
public DateTime CreatedDate { get; set; }
public DateTime? UpdatedDate { get; set; }
}
public class WorkingDays
{
public Guid Id { get; set; }
public int EmployeeId { get; set; }
public string PayPeriod { get; set; }
public int DaysWorked { get; set; }
public int? TotalWorkingDays { get; set; }
public int? AbsentDays { get; set; }
public int? LeaveTaken { get; set; }
public int? HolidaysObserved { get; set; }
public string ShiftDetails { get; set; }
public int? RemoteWorkDays { get; set; }
public string AttachmentsPath { get; set; }
public bool State { get; set; }
public DateTime CreatedDate { get; set; }
public DateTime? UpdatedDate { get; set; }
}
public class Voucher
{
public int Id { get; set; }
public string Type { get; set; }
public string Status { get; set; }
public string Comments { get; set; }
public bool State { get; set; }
public DateTime CreatedDate { get; set; }
public DateTime? UpdatedDate { get; set; }
}
public class Employee
{
public Guid Id { get; set; }
public string EmployeeName { get; set; }
public string EmployeeID { get; set; }
public string Department { get; set; }
public bool State { get; set; }
public DateTime CreatedDate { get; set; }
public DateTime? UpdatedDate { get; set; }
}
}