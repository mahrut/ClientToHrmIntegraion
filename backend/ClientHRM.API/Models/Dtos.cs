// using System;
// using Microsoft.AspNetCore.Http;

// namespace ClientHRM.API.Models
// {
//     // DTO for EmployeeMaster (Initial Migration)
//     public class EmployeeMasterDto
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
//     }

//     // DTO for TerminationType
//     public class TerminationDto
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
//         public IFormFile TerminationLetter { get; set; }
//         public string TerminationLetterPath { get; set; }
//     }

//     // DTO for RecruitmentType
//     public class RecruitmentDto
//     {
//         public Guid Id { get; set; }
//         public string FullName { get; set; }
//         public string JobTitle { get; set; }
//         public string Department { get; set; }
//         public DateTime StartDate { get; set; }
//         public decimal Salary { get; set; }
//         public IFormFile RecruitmentLetter { get; set; }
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
//     }

//     // DTO for OverTimeDetail
//     public class OvertimeDto
//     {
//         public Guid Id { get; set; }
//         public int EmployeeId { get; set; }
//         public DateTime OvertimeDate { get; set; }
//         public decimal OvertimeHours { get; set; }
//         public decimal OvertimeRate { get; set; }
//         public string OvertimeType { get; set; }
//         public string ApprovalStatus { get; set; }
//         public decimal? TotalOvertimePay { get; set; }
//         public IFormFile Attachments { get; set; }
//         public string AttachmentsPath { get; set; }
//     }

//     // DTO for OverTimeMaster
//     public class OvertimeMasterDto
//     {
//         public Guid Id { get; set; }
//         public string Description { get; set; }
//         public IFormFile Attachments { get; set; }
//         public string AttachmentsPath { get; set; }
//     }

//     // DTO for EmployeePromotionDemotion
//     public class EmployeePromotionDemotionDto
//     {
//         public Guid Id { get; set; }
//         public string EmployeeID { get; set; }
//         public int FromDesignationID { get; set; }
//         public int ToDesignationID { get; set; }
//         public DateTime Date { get; set; }
//         public IFormFile PromotionLetter { get; set; }
//         public string PromotionLetterPath { get; set; }
//     }

//     // DTO for SalaryComponentEarning
//     // public class SalaryComponentEarningDto
//     // {
//     //     public Guid Id { get; set; }
//     //     public string Description { get; set; }
//     //     public string TaxType { get; set; }
//     //     public int TaxablePartFormula { get; set; }
//     //     public int IsBasic { get; set; }
//     //     public IFormFile Attachments { get; set; }
//     //     public string AttachmentsPath { get; set; }
//     // }

//      public class SalaryComponentEarningDto
//     {
//         public Guid? Id { get; set; }
//         public string Description { get; set; }
//         public string TaxType { get; set; }
//         public int TaxablePartFormula { get; set; }
//         public int IsBasic { get; set; }
//     }
// }

//     // DTO for SalaryComponentDeduction
//     public class SalaryComponentDeductionDto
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
//         public IFormFile Attachments { get; set; }
//         public string AttachmentsPath { get; set; }
//     }

//     // DTO for Bonus
//     public class BonusDto
//     {
//         public Guid Id { get; set; }
//         public int EmployeeId { get; set; }
//         public decimal BonusAmount { get; set; }
//         public string BonusReason { get; set; }
//         public IFormFile BonusLetter { get; set; }
//         public string BonusLetterPath { get; set; }
//         public DateTime? BonusDate { get; set; }
//     }

//     // DTO for Penalty
//     public class PenaltyDto
//     {
//         public Guid Id { get; set; }
//         public int EmployeeId { get; set; }
//         public DateTime PenaltyDate { get; set; }
//         public decimal PenaltyAmount { get; set; }
//         public string Reason { get; set; }
//         public IFormFile PenaltyLetter { get; set; }
//         public string PenaltyLetterPath { get; set; }
//         public string PenaltyType { get; set; }
//         public string PenaltyDuration { get; set; }
//         public string AppealStatus { get; set; }
//         public string SupportingEvidence { get; set; }
//     }

//     // DTO for Promotion
//     public class PromotionDto
//     {
//         public Guid Id { get; set; }
//         public int EmployeeId { get; set; }
//         public string NewJobTitle { get; set; }
//         public DateTime PromotionDate { get; set; }
//         public IFormFile PromotionLetter { get; set; }
//         public string PromotionLetterPath { get; set; }
//         public decimal? NewSalary { get; set; }
//         public string DepartmentChange { get; set; }
//     }

//     // DTO for WorkingDays
//     public class WorkingDaysDto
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
//         public IFormFile Attachments { get; set; }
//         public string AttachmentsPath { get; set; }
//     }

//     // DTO for VoucherStatus
//     public class VoucherStatusDto
//     {
//         public string Status { get; set; }
//         public string Comments { get; set; }
//     }

//     // DTO for EmployeeCsvRecord
//     public class EmployeeCsvRecord
//     {
//         public int Id { get; set; }
//         public int EmployeeId { get; set; }
//         public string FullName { get; set; }
//         public DateTime HireDate { get; set; }
//         public string Department { get; set; }
//     }


using System;

namespace ClientHRM.API.Models
{
    public class EmployeeMasterDto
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
        public DateTime employementdate { get; set; } 
        public int isActive { get; set; } 
    }

    public class TerminationDto 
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
        public Microsoft.AspNetCore.Http.IFormFile TerminationLetter { get; set; }
        public string TerminationLetterPath { get; set; }
    }

    public class RecruitmentDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string JobTitle { get; set; }
        public string Department { get; set; }
        public DateTime StartDate { get; set; }
        public decimal Salary { get; set; }
        public Microsoft.AspNetCore.Http.IFormFile RecruitmentLetter { get; set; }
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
    }

    public class OvertimeDto
    {
        public Guid Id { get; set; }
        public int EmployeeId { get; set; }
        public DateTime OvertimeDate { get; set; }
        public decimal OvertimeHours { get; set; }
        public decimal OvertimeRate { get; set; }
        public string OvertimeType { get; set; }
        public string ApprovalStatus { get; set; }
        public decimal? TotalOvertimePay { get; set; }
        public Microsoft.AspNetCore.Http.IFormFile Attachments { get; set; }
        public string AttachmentsPath { get; set; }
    }

    public class OvertimeMasterDto
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public Microsoft.AspNetCore.Http.IFormFile Attachments { get; set; }
        public string AttachmentsPath { get; set; }
    }

    public class EmployeePromotionDemotionDto
    {
        public Guid Id { get; set; }
        public string EmployeeID { get; set; }
        public int FromDesignationID { get; set; }
        public int ToDesignationID { get; set; }
        public DateTime Date { get; set; }
        public Microsoft.AspNetCore.Http.IFormFile PromotionLetter { get; set; }
        public string PromotionLetterPath { get; set; }
    }

    public class SalaryComponentEarningDto
    {
        public int? Id { get; set; }
        public string Description { get; set; }
        public string TaxType { get; set; }
        public int TaxablePartFormula { get; set; }
        public int IsBasic { get; set; }
    }

    public class SalaryComponentDeductionDto
    {
        public int Id { get; set; }
        public string descreption { get; set; }
        public int isIncomeTax { get; set; }
        public int isPension { get; set; }
        public int isComputed { get; set; }  // Replaced IsProfessionalTax and IsBasic with IsComputed to match DB
        public float basicSalaryPercentage { get; set; }
        public int isManual { get; set; }
        public int isDeductionFromStaff { get; set; }
        // Removed IFormFile Attachments and AttachmentsPath to match DB (no file field shown)
    }

    public class BonusDto
    {
        public Guid Id { get; set; }
        public int EmployeeId { get; set; }
        public decimal BonusAmount { get; set; }
        public string BonusReason { get; set; }
        public Microsoft.AspNetCore.Http.IFormFile BonusLetter { get; set; }
        public string BonusLetterPath { get; set; }
        public DateTime? BonusDate { get; set; }
    }

    public class PenaltyDto
    {
        public Guid Id { get; set; }
        public int EmployeeId { get; set; }
        public DateTime PenaltyDate { get; set; }
        public decimal PenaltyAmount { get; set; }
        public string Reason { get; set; }
        public Microsoft.AspNetCore.Http.IFormFile PenaltyLetter { get; set; }
        public string PenaltyLetterPath { get; set; }
        public string PenaltyType { get; set; }
        public string PenaltyDuration { get; set; }
        public string AppealStatus { get; set; }
        public string SupportingEvidence { get; set; }
    }

    public class PromotionDto
    {
        public Guid Id { get; set; }
        public int EmployeeId { get; set; }
        public string NewJobTitle { get; set; }
        public DateTime PromotionDate { get; set; }
        public Microsoft.AspNetCore.Http.IFormFile PromotionLetter { get; set; }
        public string PromotionLetterPath { get; set; }
        public decimal? NewSalary { get; set; }
        public string DepartmentChange { get; set; }
    }

    public class WorkingDaysDto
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
        public Microsoft.AspNetCore.Http.IFormFile Attachments { get; set; }
        public string AttachmentsPath { get; set; }
    }

    public class VoucherStatusDto
    {
        public string Status { get; set; }
        public string Comments { get; set; }
    }

    public class EmployeeCsvRecord
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public DateTime HireDate { get; set; }
        public string Department { get; set; }
    }
}