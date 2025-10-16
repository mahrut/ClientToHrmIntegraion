using Microsoft.EntityFrameworkCore;
using ClientHRM.API.Data;
using ClientHRM.API.Models;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
using System;
using System.IO;
using OfficeOpenXml;

namespace ClientHRM.API.Services
{
    public class HrmService
    {
        private readonly HrmDbContext _context;

        public HrmService(HrmDbContext context)
        {
            _context = context;
        }



        // EmployeeMaster Methods (updated for int Id, added/matched columns, removed State/Created/Updated)
        public async Task<IEnumerable<EmployeeMasterDto>> GetEmployeeMastersAsync()
        {
            return await _context.Employee
                .Select(e => new EmployeeMasterDto
                {
                    Id = e.Id,
                    EmployeeName = e.EmployeeName,
                    EmployeeID = e.EmployeeID,
                    EmployeeDesignationID = e.EmployeeDesignationID,
                    EmployeeLedgerID = e.EmployeeLedgerID,
                    EmployeeBranch = e.EmployeeBranch,
                    RecruitmentModeID = e.RecruitmentModeID,
                    EmployeeCategoryID = e.EmployeeCategoryID,
                    Country = e.Country,
                    Region = e.Region,
                    City = e.City,
                    Woreda = e.Woreda,
                    HouseNo = e.HouseNo,
                    MobilePersonal = e.MobilePersonal,
                    MobileEmergency = e.MobileEmergency,
                    employeeFingurePrintId = e.employeeFingurePrintId,
                    shiftId = e.shiftId,
                    registrationdate = e.registrationdate,
                    employementdate = e.employementdate,
                    isActive = e.isActive
                })
                .ToListAsync();
        }

        public async Task<EmployeeMasterDto> GetEmployeeMasterByIdAsync(int id)
        {
            var entity = await _context.Employee
                .FirstOrDefaultAsync(e => e.Id == id);
            if (entity == null) return null;
            return new EmployeeMasterDto
            {
                Id = entity.Id,
                EmployeeName = entity.EmployeeName,
                EmployeeID = entity.EmployeeID,
                EmployeeDesignationID = entity.EmployeeDesignationID,
                EmployeeLedgerID = entity.EmployeeLedgerID,
                EmployeeBranch = entity.EmployeeBranch,
                RecruitmentModeID = entity.RecruitmentModeID,
                EmployeeCategoryID = entity.EmployeeCategoryID,
                Country = entity.Country,
                Region = entity.Region,
                City = entity.City,
                Woreda = entity.Woreda,
                HouseNo = entity.HouseNo,
                MobilePersonal = entity.MobilePersonal,
                MobileEmergency = entity.MobileEmergency,
                employeeFingurePrintId = entity.employeeFingurePrintId,
                shiftId = entity.shiftId,
                registrationdate = entity.registrationdate,
                employementdate = entity.employementdate,
                isActive = entity.isActive
            };
        }

        public async Task<object> ProcessInitialMigrationAsync(List<EmployeeMasterDto> employees)
        {
            foreach (var dto in employees)
            {
                var entity = new EmployeeMaster
                {
                    // Id not set (identity in DB)
                    EmployeeName = dto.EmployeeName,
                    EmployeeID = dto.EmployeeID,
                    EmployeeDesignationID = dto.EmployeeDesignationID,
                    EmployeeLedgerID = dto.EmployeeLedgerID,
                    EmployeeBranch = dto.EmployeeBranch,
                    RecruitmentModeID = dto.RecruitmentModeID,
                    EmployeeCategoryID = dto.EmployeeCategoryID,
                    Country = dto.Country,
                    Region = dto.Region,
                    City = dto.City,
                    Woreda = dto.Woreda,
                    HouseNo = dto.HouseNo,
                    MobilePersonal = dto.MobilePersonal,
                    MobileEmergency = dto.MobileEmergency,
                    employeeFingurePrintId = dto.employeeFingurePrintId,
                    shiftId = dto.shiftId,
                    registrationdate = dto.registrationdate,
                    employementdate = dto.employementdate,
                    isActive = dto.isActive
                };
                _context.Employee.Add(entity);
            }
            await _context.SaveChangesAsync();
            return new { message = "Initial migration processed successfully" };
        }

        public async Task<EmployeeMasterDto> UpdateEmployeeMasterAsync(int id, EmployeeMasterDto employee)
        {
            var entity = await _context.Employee
                .FirstOrDefaultAsync(e => e.Id == id);
            if (entity == null) return null;
            entity.EmployeeName = employee.EmployeeName;
            entity.EmployeeID = employee.EmployeeID;
            entity.EmployeeDesignationID = employee.EmployeeDesignationID;
            entity.EmployeeLedgerID = employee.EmployeeLedgerID;
            entity.EmployeeBranch = employee.EmployeeBranch;
            entity.RecruitmentModeID = employee.RecruitmentModeID;
            entity.EmployeeCategoryID = employee.EmployeeCategoryID;
            entity.Country = employee.Country;
            entity.Region = employee.Region;
            entity.City = employee.City;
            entity.Woreda = employee.Woreda;
            entity.HouseNo = employee.HouseNo;
            entity.MobilePersonal = employee.MobilePersonal;
            entity.MobileEmergency = employee.MobileEmergency;
            entity.employeeFingurePrintId = employee.employeeFingurePrintId;
            entity.shiftId = employee.shiftId;
            entity.registrationdate = employee.registrationdate;
            entity.employementdate = employee.employementdate;
            entity.isActive = employee.isActive;
            await _context.SaveChangesAsync();
            return new EmployeeMasterDto
            {
                Id = entity.Id,
                EmployeeName = entity.EmployeeName,
                EmployeeID = entity.EmployeeID,
                EmployeeDesignationID = entity.EmployeeDesignationID,
                EmployeeLedgerID = entity.EmployeeLedgerID,
                EmployeeBranch = entity.EmployeeBranch,
                RecruitmentModeID = entity.RecruitmentModeID,
                EmployeeCategoryID = entity.EmployeeCategoryID,
                Country = entity.Country,
                Region = entity.Region,
                City = entity.City,
                Woreda = entity.Woreda,
                HouseNo = entity.HouseNo,
                MobilePersonal = entity.MobilePersonal,
                MobileEmergency = entity.MobileEmergency,
                employeeFingurePrintId = entity.employeeFingurePrintId,
                shiftId = entity.shiftId,
                registrationdate = entity.registrationdate,
                employementdate = entity.employementdate,
                isActive = entity.isActive
            };
        }

        public async Task<bool> DeleteEmployeeMasterAsync(int id)
        {
            var entity = await _context.Employee
                .FirstOrDefaultAsync(e => e.Id == id);
            if (entity == null) return false;
            _context.Employee.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<object> ProcessEmployeeExcelAsync(Stream stream)
        {
            try
            {
                var employees = new List<EmployeeMaster>();

                using (var package = new ExcelPackage(stream))
                {
                    var worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;

                    for (int row = 2; row <= rowCount; row++)
                    {
                        // Map Excel columns to EmployeeMaster entity (ignoring EmailPersonal, EmailOfficial)
                        var employee = new EmployeeMaster
                        {
                            EmployeeID = worksheet.Cells[row, 1].Value?.ToString()?.Trim(),
                            EmployeeName = worksheet.Cells[row, 2].Value?.ToString()?.Trim(),
                            EmployeeDesignationID = int.TryParse(worksheet.Cells[row, 3].Value?.ToString(), out int desId) ? desId : 0,
                            EmployeeLedgerID = worksheet.Cells[row, 4].Value?.ToString()?.Trim(),
                            RecruitmentModeID = int.TryParse(worksheet.Cells[row, 5].Value?.ToString(), out int recId) ? recId : null,
                            EmployeeCategoryID = int.TryParse(worksheet.Cells[row, 6].Value?.ToString(), out int catId) ? catId : null,
                            Country = worksheet.Cells[row, 7].Value?.ToString()?.Trim(),
                            City = worksheet.Cells[row, 8].Value?.ToString()?.Trim(),
                            Woreda = worksheet.Cells[row, 9].Value?.ToString()?.Trim(), // Work Location
                            MobilePersonal = worksheet.Cells[row, 10].Value?.ToString()?.Trim(),
                            MobileEmergency = worksheet.Cells[row, 11].Value?.ToString()?.Trim(),
                            // Skip EmailPersonal (col 12) and EmailOfficial (col 13)
                            employeeFingurePrintId = worksheet.Cells[row, 14].Value?.ToString()?.StartsWith("FP") == true ? int.Parse(worksheet.Cells[row, 14].Value.ToString().Replace("FP", "")) : null,
                            shiftId = int.TryParse(worksheet.Cells[row, 15].Value?.ToString(), out int shift) ? shift : null,
                            registrationdate = worksheet.Cells[row, 16].Value != null ? DateTime.FromOADate(double.Parse(worksheet.Cells[row, 16].Value.ToString())) : DateTime.Now,
                            employementdate = worksheet.Cells[row, 17].Value != null ? DateTime.FromOADate(double.Parse(worksheet.Cells[row, 17].Value.ToString())) : DateTime.Now,
                            isActive = int.TryParse(worksheet.Cells[row, 18].Value?.ToString(), out int active) ? active : 1
                        };

                        employees.Add(employee);
                    }
                }

                _context.Employee.AddRange(employees);
                await _context.SaveChangesAsync();

                return new { Message = "Excel data processed and saved successfully", Count = employees.Count };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ProcessEmployeeExcelAsync: {ex.Message}\nStack Trace: {ex.StackTrace}");
                throw;
            }
        }



        // TerminationType Methods
        public async Task<IEnumerable<TerminationDto>> GetTerminationTypesAsync()
        {
            return await _context.Set<ClientHRM.API.Data.Termination>()
                .Where(t => t.State)
                .Select(t => new TerminationDto
                {
                    Id = t.Id,
                    EmployeeId = t.EmployeeId,
                    FullName = t.FullName,
                    TerminationDate = t.TerminationDate,
                    Reason = t.Reason,
                    LastWorkingDay = t.LastWorkingDay,
                    NoticePeriodServed = t.NoticePeriodServed,
                    SeverancePay = t.SeverancePay,
                    UnusedLeaveBalance = t.UnusedLeaveBalance,
                    OutstandingDues = t.OutstandingDues,
                    BenefitsTerminationDetails = t.BenefitsTerminationDetails,
                    RehireEligibility = t.RehireEligibility,
                    TerminationLetterPath = t.TerminationLetterPath
                })
                .ToListAsync();
        }

        public async Task<TerminationDto> GetTerminationTypeByIdAsync(Guid id)
        {
            var entity = await _context.Set<ClientHRM.API.Data.Termination>()
                .FirstOrDefaultAsync(t => t.Id == id && t.State);
            if (entity == null) return null;
            return new TerminationDto
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                FullName = entity.FullName,
                TerminationDate = entity.TerminationDate,
                Reason = entity.Reason,
                LastWorkingDay = entity.LastWorkingDay,
                NoticePeriodServed = entity.NoticePeriodServed,
                SeverancePay = entity.SeverancePay,
                UnusedLeaveBalance = entity.UnusedLeaveBalance,
                OutstandingDues = entity.OutstandingDues,
                BenefitsTerminationDetails = entity.BenefitsTerminationDetails,
                RehireEligibility = entity.RehireEligibility,
                TerminationLetterPath = entity.TerminationLetterPath
            };
        }

        public async Task<object> SubmitTerminationAsync(TerminationDto termination)
        {
            var entity = new ClientHRM.API.Data.Termination
            {
                Id = Guid.NewGuid(),
                EmployeeId = termination.EmployeeId,
                FullName = termination.FullName,
                TerminationDate = termination.TerminationDate,
                Reason = termination.Reason,
                LastWorkingDay = termination.LastWorkingDay,
                NoticePeriodServed = termination.NoticePeriodServed,
                SeverancePay = termination.SeverancePay ?? 0,
                UnusedLeaveBalance = termination.UnusedLeaveBalance ?? 0,
                OutstandingDues = termination.OutstandingDues ?? 0,
                BenefitsTerminationDetails = termination.BenefitsTerminationDetails,
                RehireEligibility = termination.RehireEligibility ?? false,
                TerminationLetterPath = termination.TerminationLetterPath,
                State = true,
                CreatedDate = DateTime.UtcNow
            };
            _context.Set<ClientHRM.API.Data.Termination>().Add(entity);
            await _context.SaveChangesAsync();
            return new { message = "Termination submitted successfully", Id = entity.Id };
        }

        public async Task<TerminationDto> UpdateTerminationTypeAsync(Guid id, TerminationDto dto)
        {
            var entity = await _context.Set<ClientHRM.API.Data.Termination>()
                .FirstOrDefaultAsync(t => t.Id == id && t.State);
            if (entity == null) return null;
            entity.EmployeeId = dto.EmployeeId;
            entity.FullName = dto.FullName;
            entity.TerminationDate = dto.TerminationDate;
            entity.Reason = dto.Reason;
            entity.LastWorkingDay = dto.LastWorkingDay;
            entity.NoticePeriodServed = dto.NoticePeriodServed;
            entity.SeverancePay = dto.SeverancePay ?? entity.SeverancePay;
            entity.UnusedLeaveBalance = dto.UnusedLeaveBalance ?? entity.UnusedLeaveBalance;
            entity.OutstandingDues = dto.OutstandingDues ?? entity.OutstandingDues;
            entity.BenefitsTerminationDetails = dto.BenefitsTerminationDetails;
            entity.RehireEligibility = dto.RehireEligibility ?? entity.RehireEligibility;
            entity.TerminationLetterPath = dto.TerminationLetterPath ?? entity.TerminationLetterPath;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new TerminationDto
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                FullName = entity.FullName,
                TerminationDate = entity.TerminationDate,
                Reason = entity.Reason,
                LastWorkingDay = entity.LastWorkingDay,
                NoticePeriodServed = entity.NoticePeriodServed,
                SeverancePay = entity.SeverancePay,
                UnusedLeaveBalance = entity.UnusedLeaveBalance,
                OutstandingDues = entity.OutstandingDues,
                BenefitsTerminationDetails = entity.BenefitsTerminationDetails,
                RehireEligibility = entity.RehireEligibility,
                TerminationLetterPath = entity.TerminationLetterPath
            };
        }

        public async Task<bool> DeleteTerminationTypeAsync(Guid id)
        {
            var entity = await _context.Set<ClientHRM.API.Data.Termination>()
                .FirstOrDefaultAsync(t => t.Id == id && t.State);
            if (entity == null) return false;
            entity.State = false;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        // RecruitmentType Methods
        public async Task<IEnumerable<RecruitmentDto>> GetRecruitmentTypesAsync()
        {
            return await _context.Set<ClientHRM.API.Data.Recruitment>()
                .Where(r => r.State)
                .Select(r => new RecruitmentDto
                {
                    Id = r.Id,
                    FullName = r.FullName,
                    JobTitle = r.JobTitle,
                    Department = r.Department,
                    StartDate = r.StartDate,
                    Salary = r.Salary,
                    RecruitmentLetterPath = r.RecruitmentLetterPath,
                    DateOfBirth = r.DateOfBirth,
                    ContactInformation = r.ContactInformation,
                    EmploymentType = r.EmploymentType,
                    ProbationPeriod = r.ProbationPeriod,
                    ReportingManager = r.ReportingManager,
                    Qualifications = r.Qualifications,
                    BankDetails = r.BankDetails,
                    TaxId = r.TaxId,
                    EmergencyContact = r.EmergencyContact
                })
                .ToListAsync();
        }

        public async Task<RecruitmentDto> GetRecruitmentTypeByIdAsync(Guid id)
        {
            var entity = await _context.Set<ClientHRM.API.Data.Recruitment>()
                .FirstOrDefaultAsync(r => r.Id == id && r.State);
            if (entity == null) return null;
            return new RecruitmentDto
            {
                Id = entity.Id,
                FullName = entity.FullName,
                JobTitle = entity.JobTitle,
                Department = entity.Department,
                StartDate = entity.StartDate,
                Salary = entity.Salary,
                RecruitmentLetterPath = entity.RecruitmentLetterPath,
                DateOfBirth = entity.DateOfBirth,
                ContactInformation = entity.ContactInformation,
                EmploymentType = entity.EmploymentType,
                ProbationPeriod = entity.ProbationPeriod,
                ReportingManager = entity.ReportingManager,
                Qualifications = entity.Qualifications,
                BankDetails = entity.BankDetails,
                TaxId = entity.TaxId,
                EmergencyContact = entity.EmergencyContact
            };
        }

        public async Task<object> SubmitRecruitmentAsync(RecruitmentDto recruitment)
        {
            var entity = new ClientHRM.API.Data.Recruitment
            {
                Id = Guid.NewGuid(),
                FullName = recruitment.FullName,
                JobTitle = recruitment.JobTitle,
                Department = recruitment.Department,
                StartDate = recruitment.StartDate,
                Salary = recruitment.Salary,
                RecruitmentLetterPath = recruitment.RecruitmentLetterPath,
                DateOfBirth = recruitment.DateOfBirth,
                ContactInformation = recruitment.ContactInformation,
                EmploymentType = recruitment.EmploymentType,
                ProbationPeriod = recruitment.ProbationPeriod,
                ReportingManager = recruitment.ReportingManager,
                Qualifications = recruitment.Qualifications,
                BankDetails = recruitment.BankDetails,
                TaxId = recruitment.TaxId,
                EmergencyContact = recruitment.EmergencyContact,
                State = true,
                CreatedDate = DateTime.UtcNow
            };
            _context.Set<ClientHRM.API.Data.Recruitment>().Add(entity);
            await _context.SaveChangesAsync();
            return new { message = "Recruitment submitted successfully", Id = entity.Id };
        }

        public async Task<RecruitmentDto> UpdateRecruitmentTypeAsync(Guid id, RecruitmentDto dto)
        {
            var entity = await _context.Set<ClientHRM.API.Data.Recruitment>()
                .FirstOrDefaultAsync(r => r.Id == id && r.State);
            if (entity == null) return null;
            entity.FullName = dto.FullName;
            entity.JobTitle = dto.JobTitle;
            entity.Department = dto.Department;
            entity.StartDate = dto.StartDate;
            entity.Salary = dto.Salary;
            entity.RecruitmentLetterPath = dto.RecruitmentLetterPath ?? entity.RecruitmentLetterPath;
            entity.DateOfBirth = dto.DateOfBirth;
            entity.ContactInformation = dto.ContactInformation;
            entity.EmploymentType = dto.EmploymentType;
            entity.ProbationPeriod = dto.ProbationPeriod;
            entity.ReportingManager = dto.ReportingManager;
            entity.Qualifications = dto.Qualifications;
            entity.BankDetails = dto.BankDetails;
            entity.TaxId = dto.TaxId;
            entity.EmergencyContact = dto.EmergencyContact;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new RecruitmentDto
            {
                Id = entity.Id,
                FullName = entity.FullName,
                JobTitle = entity.JobTitle,
                Department = entity.Department,
                StartDate = entity.StartDate,
                Salary = entity.Salary,
                RecruitmentLetterPath = entity.RecruitmentLetterPath,
                DateOfBirth = entity.DateOfBirth,
                ContactInformation = entity.ContactInformation,
                EmploymentType = entity.EmploymentType,
                ProbationPeriod = entity.ProbationPeriod,
                ReportingManager = entity.ReportingManager,
                Qualifications = entity.Qualifications,
                BankDetails = entity.BankDetails,
                TaxId = entity.TaxId,
                EmergencyContact = entity.EmergencyContact
            };
        }

        public async Task<bool> DeleteRecruitmentTypeAsync(Guid id)
        {
            var entity = await _context.Set<ClientHRM.API.Data.Recruitment>()
                .FirstOrDefaultAsync(r => r.Id == id && r.State);
            if (entity == null) return false;
            entity.State = false;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        // OverTimeDetail Methods
        public async Task<IEnumerable<OvertimeDto>> GetOverTimeDetailsAsync()
        {
            return await _context.Set<ClientHRM.API.Data.Overtime>()
                .Where(o => o.State)
                .Select(o => new OvertimeDto
                {
                    Id = o.Id,
                    EmployeeId = o.EmployeeId,
                    OvertimeDate = o.OvertimeDate,
                    OvertimeHours = o.OvertimeHours,
                    OvertimeRate = o.OvertimeRate,
                    OvertimeType = o.OvertimeType,
                    ApprovalStatus = o.ApprovalStatus,
                    TotalOvertimePay = o.TotalOvertimePay,
                    AttachmentsPath = o.AttachmentsPath
                })
                .ToListAsync();
        }

        public async Task<OvertimeDto> GetOverTimeDetailByIdAsync(Guid id)
        {
            var entity = await _context.Set<ClientHRM.API.Data.Overtime>()
                .FirstOrDefaultAsync(o => o.Id == id && o.State);
            if (entity == null) return null;
            return new OvertimeDto
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                OvertimeDate = entity.OvertimeDate,
                OvertimeHours = entity.OvertimeHours,
                OvertimeRate = entity.OvertimeRate,
                OvertimeType = entity.OvertimeType,
                ApprovalStatus = entity.ApprovalStatus,
                TotalOvertimePay = entity.TotalOvertimePay,
                AttachmentsPath = entity.AttachmentsPath
            };
        }

        public async Task<object> SubmitOverTimeDetailAsync(OvertimeDto overtime)
        {
            var entity = new ClientHRM.API.Data.Overtime
            {
                Id = Guid.NewGuid(),
                EmployeeId = overtime.EmployeeId,
                OvertimeDate = overtime.OvertimeDate,
                OvertimeHours = overtime.OvertimeHours,
                OvertimeRate = overtime.OvertimeRate,
                OvertimeType = overtime.OvertimeType,
                ApprovalStatus = overtime.ApprovalStatus,
                TotalOvertimePay = overtime.TotalOvertimePay ?? 0,
                AttachmentsPath = overtime.AttachmentsPath,
                State = true,
                CreatedDate = DateTime.UtcNow
            };
            _context.Set<ClientHRM.API.Data.Overtime>().Add(entity);
            await _context.SaveChangesAsync();
            return new { message = "Overtime submitted successfully", Id = entity.Id };
        }

        public async Task<OvertimeDto> UpdateOverTimeDetailAsync(Guid id, OvertimeDto dto)
        {
            var entity = await _context.Set<ClientHRM.API.Data.Overtime>()
                .FirstOrDefaultAsync(o => o.Id == id && o.State);
            if (entity == null) return null;
            entity.EmployeeId = dto.EmployeeId;
            entity.OvertimeDate = dto.OvertimeDate;
            entity.OvertimeHours = dto.OvertimeHours;
            entity.OvertimeRate = dto.OvertimeRate;
            entity.OvertimeType = dto.OvertimeType;
            entity.ApprovalStatus = dto.ApprovalStatus;
            entity.TotalOvertimePay = dto.TotalOvertimePay ?? entity.TotalOvertimePay;
            entity.AttachmentsPath = dto.AttachmentsPath ?? entity.AttachmentsPath;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new OvertimeDto
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                OvertimeDate = entity.OvertimeDate,
                OvertimeHours = entity.OvertimeHours,
                OvertimeRate = entity.OvertimeRate,
                OvertimeType = entity.OvertimeType,
                ApprovalStatus = entity.ApprovalStatus,
                TotalOvertimePay = entity.TotalOvertimePay,
                AttachmentsPath = entity.AttachmentsPath
            };
        }

        public async Task<bool> DeleteOverTimeDetailAsync(Guid id)
        {
            var entity = await _context.Set<ClientHRM.API.Data.Overtime>()
                .FirstOrDefaultAsync(o => o.Id == id && o.State);
            if (entity == null) return false;
            entity.State = false;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        // EmployeePromotionDemotion Methods
        public async Task<IEnumerable<EmployeePromotionDemotionDto>> GetEmployeePromotionDemotionsAsync()
        {
            return await _context.Set<ClientHRM.API.Data.EmployeePromotionDemotion>()
                .Where(p => p.State)
                .Select(p => new EmployeePromotionDemotionDto
                {
                    Id = p.Id,
                    EmployeeID = p.EmployeeID,
                    FromDesignationID = p.FromDesignationID,
                    ToDesignationID = p.ToDesignationID,
                    Date = p.Date,
                    PromotionLetterPath = p.PromotionLetterPath
                })
                .ToListAsync();
        }

        public async Task<EmployeePromotionDemotionDto> GetEmployeePromotionDemotionByIdAsync(Guid id)
        {
            var entity = await _context.Set<ClientHRM.API.Data.EmployeePromotionDemotion>()
                .FirstOrDefaultAsync(p => p.Id == id && p.State);
            if (entity == null) return null;
            return new EmployeePromotionDemotionDto
            {
                Id = entity.Id,
                EmployeeID = entity.EmployeeID,
                FromDesignationID = entity.FromDesignationID,
                ToDesignationID = entity.ToDesignationID,
                Date = entity.Date,
                PromotionLetterPath = entity.PromotionLetterPath
            };
        }

        public async Task<object> SubmitPromotionAsync(EmployeePromotionDemotionDto promotion)
        {
            var entity = new ClientHRM.API.Data.EmployeePromotionDemotion
            {
                Id = Guid.NewGuid(),
                EmployeeID = promotion.EmployeeID,
                FromDesignationID = promotion.FromDesignationID,
                ToDesignationID = promotion.ToDesignationID,
                Date = promotion.Date,
                PromotionLetterPath = promotion.PromotionLetterPath,
                State = true,
                CreatedDate = DateTime.UtcNow
            };
            _context.Set<ClientHRM.API.Data.EmployeePromotionDemotion>().Add(entity);
            await _context.SaveChangesAsync();
            return new { message = "Promotion submitted successfully", Id = entity.Id };
        }

        public async Task<EmployeePromotionDemotionDto> UpdateEmployeePromotionDemotionAsync(Guid id, EmployeePromotionDemotionDto dto)
        {
            var entity = await _context.Set<ClientHRM.API.Data.EmployeePromotionDemotion>()
                .FirstOrDefaultAsync(p => p.Id == id && p.State);
            if (entity == null) return null;
            entity.EmployeeID = dto.EmployeeID;
            entity.FromDesignationID = dto.FromDesignationID;
            entity.ToDesignationID = dto.ToDesignationID;
            entity.Date = dto.Date;
            entity.PromotionLetterPath = dto.PromotionLetterPath ?? entity.PromotionLetterPath;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new EmployeePromotionDemotionDto
            {
                Id = entity.Id,
                EmployeeID = entity.EmployeeID,
                FromDesignationID = entity.FromDesignationID,
                ToDesignationID = entity.ToDesignationID,
                Date = entity.Date,
                PromotionLetterPath = entity.PromotionLetterPath
            };
        }

        public async Task<bool> DeleteEmployeePromotionDemotionAsync(Guid id)
        {
            var entity = await _context.Set<ClientHRM.API.Data.EmployeePromotionDemotion>()
                .FirstOrDefaultAsync(p => p.Id == id && p.State);
            if (entity == null) return false;
            entity.State = false;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }



        public async Task<IEnumerable<SalaryComponentEarningDto>> GetSalaryComponentEarningsAsync()
        {
            return await _context.Earnings
                .Select(e => new SalaryComponentEarningDto
                {
                    // Id = e.id,
                    Description = e.descreption,
                    TaxType = e.TaxType,
                    TaxablePartFormula = e.taxablePartFormula,
                    IsBasic = e.isBasic
                })
                .ToListAsync();
        }

        public async Task<SalaryComponentEarningDto> GetSalaryComponentEarningByIdAsync(int id)
        {
            var entity = await _context.Earnings
                .FirstOrDefaultAsync(e => e.id == id);
            if (entity == null) return null;
            return new SalaryComponentEarningDto
            {
                // Id = entity.id,
                Description = entity.descreption,
                TaxType = entity.TaxType,
                TaxablePartFormula = entity.taxablePartFormula,
                IsBasic = entity.isBasic
            };
        }

        public async Task<object> SubmitEarningsAsync(SalaryComponentEarningDto earning)
        {
            try
            {
                Console.WriteLine($"Received DTO: {System.Text.Json.JsonSerializer.Serialize(earning)}");
                if (earning == null)
                {
                    throw new ArgumentNullException(nameof(earning), "Earning DTO is null");
                }
                if (string.IsNullOrEmpty(earning.Description))
                {
                    throw new ArgumentException("Description is required", nameof(earning.Description));
                }

                var entity = new SalaryComponentEarning
                {
                    // id is auto-generated by IDENTITY
                    descreption = earning.Description,
                    TaxType = earning.TaxType,
                    taxablePartFormula = earning.TaxablePartFormula,
                    isBasic = earning.IsBasic
                };

                Console.WriteLine($"Entity to save: {System.Text.Json.JsonSerializer.Serialize(entity)}");
                await _context.Earnings.AddAsync(entity);
                Console.WriteLine("Calling SaveChangesAsync...");
                await _context.SaveChangesAsync();
                Console.WriteLine("SaveChangesAsync completed");

                return new { Message = "Earning saved successfully", Id = entity.id };
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine($"DbUpdateException: {ex.Message}");
                Console.WriteLine($"Inner Exception: {ex.InnerException?.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                throw new Exception("Database update failed.", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Service error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                throw;
            }
        }

        public async Task<SalaryComponentEarningDto> UpdateSalaryComponentEarningAsync(int id, SalaryComponentEarningDto dto)
        {
            var entity = await _context.Earnings
                .FirstOrDefaultAsync(e => e.id == id);
            if (entity == null) return null;

            entity.descreption = dto.Description;
            entity.TaxType = dto.TaxType;
            entity.taxablePartFormula = dto.TaxablePartFormula;
            entity.isBasic = dto.IsBasic;

            await _context.SaveChangesAsync();
            return new SalaryComponentEarningDto
            {
                // Id = entity.id,
                Description = entity.descreption,
                TaxType = entity.TaxType,
                TaxablePartFormula = entity.taxablePartFormula,
                IsBasic = entity.isBasic
            };
        }

        public async Task<bool> DeleteSalaryComponentEarningAsync(int id)
        {
            var entity = await _context.Earnings
                .FirstOrDefaultAsync(e => e.id == id);
            if (entity == null) return false;

            _context.Earnings.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }




        // SalaryComponentDeduction Methods (updated for int Id, matched columns, removed State/Created/Updated)
        public async Task<IEnumerable<SalaryComponentDeductionDto>> GetSalaryComponentDeductionsAsync()
        {
            return await _context.Deductions
                .Select(d => new SalaryComponentDeductionDto
                {
                    Id = d.Id,
                    descreption = d.descreption,
                    isIncomeTax = d.isIncomeTax,
                    isPension = d.isPension,
                    isComputed = d.isComputed,
                    basicSalaryPercentage = d.basicSalaryPercentage,
                    isManual = d.isManual,
                    isDeductionFromStaff = d.isDeductionFromStaff
                })
                .ToListAsync();
        }

        public async Task<SalaryComponentDeductionDto> GetSalaryComponentDeductionByIdAsync(int id)
        {
            var entity = await _context.Deductions
                .FirstOrDefaultAsync(d => d.Id == id);
            if (entity == null) return null;
            return new SalaryComponentDeductionDto
            {
                Id = entity.Id,
                descreption = entity.descreption,
                isIncomeTax = entity.isIncomeTax,
                isPension = entity.isPension,
                isComputed = entity.isComputed,
                basicSalaryPercentage = entity.basicSalaryPercentage,
                isManual = entity.isManual,
                isDeductionFromStaff = entity.isDeductionFromStaff
            };
        }

        public async Task<object> SubmitDeductionsAsync(SalaryComponentDeductionDto deduction)
        {
            var entity = new SalaryComponentDeduction
            {
                // Id not set (identity in DB)
                descreption = deduction.descreption,
                isIncomeTax = deduction.isIncomeTax,
                isPension = deduction.isPension,
                isComputed = deduction.isComputed,
                basicSalaryPercentage = deduction.basicSalaryPercentage,
                isManual = deduction.isManual,
                isDeductionFromStaff = deduction.isDeductionFromStaff
            };
            _context.Deductions.Add(entity);
            await _context.SaveChangesAsync();
            return new { message = "Deductions submitted successfully", Id = entity.Id };
        }

        public async Task<SalaryComponentDeductionDto> UpdateSalaryComponentDeductionAsync(int id, SalaryComponentDeductionDto dto)
        {
            var entity = await _context.Deductions
                .FirstOrDefaultAsync(d => d.Id == id);
            if (entity == null) return null;
            entity.descreption = dto.descreption;
            entity.isIncomeTax = dto.isIncomeTax;
            entity.isPension = dto.isPension;
            entity.isComputed = dto.isComputed;
            entity.basicSalaryPercentage = dto.basicSalaryPercentage;
            entity.isManual = dto.isManual;
            entity.isDeductionFromStaff = dto.isDeductionFromStaff;
            await _context.SaveChangesAsync();
            return new SalaryComponentDeductionDto
            {
                Id = entity.Id,
                descreption = entity.descreption,
                isIncomeTax = entity.isIncomeTax,
                isPension = entity.isPension,
                isComputed = entity.isComputed,
                basicSalaryPercentage = entity.basicSalaryPercentage,
                isManual = entity.isManual,
                isDeductionFromStaff = entity.isDeductionFromStaff
            };
        }

        public async Task<bool> DeleteSalaryComponentDeductionAsync(int id)
        {
            var entity = await _context.Deductions
                .FirstOrDefaultAsync(d => d.Id == id);
            if (entity == null) return false;
            _context.Deductions.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }









        // Bonus Methods
        public async Task<IEnumerable<BonusDto>> GetBonusesAsync()
        {
            return await _context.Set<ClientHRM.API.Data.Bonus>()
                .Where(b => b.State)
                .Select(b => new BonusDto
                {
                    Id = b.Id,
                    EmployeeId = b.EmployeeId,
                    BonusAmount = b.BonusAmount,
                    BonusReason = b.BonusReason,
                    BonusLetterPath = b.BonusLetterPath,
                    BonusDate = b.BonusDate
                })
                .ToListAsync();
        }

        public async Task<BonusDto> GetBonusByIdAsync(Guid id)
        {
            var entity = await _context.Set<ClientHRM.API.Data.Bonus>()
                .FirstOrDefaultAsync(b => b.Id == id && b.State);
            if (entity == null) return null;
            return new BonusDto
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                BonusAmount = entity.BonusAmount,
                BonusReason = entity.BonusReason,
                BonusLetterPath = entity.BonusLetterPath,
                BonusDate = entity.BonusDate
            };
        }

        public async Task<object> SubmitBonusAsync(BonusDto bonus)
        {
            var entity = new ClientHRM.API.Data.Bonus
            {
                Id = Guid.NewGuid(),
                EmployeeId = bonus.EmployeeId,
                BonusAmount = bonus.BonusAmount,
                BonusReason = bonus.BonusReason,
                BonusLetterPath = bonus.BonusLetterPath,
                BonusDate = bonus.BonusDate,
                State = true,
                CreatedDate = DateTime.UtcNow
            };
            _context.Set<ClientHRM.API.Data.Bonus>().Add(entity);
            await _context.SaveChangesAsync();
            return new { message = "Bonus submitted successfully", Id = entity.Id };
        }

        public async Task<BonusDto> UpdateBonusAsync(Guid id, BonusDto dto)
        {
            var entity = await _context.Set<ClientHRM.API.Data.Bonus>()
                .FirstOrDefaultAsync(b => b.Id == id && b.State);
            if (entity == null) return null;
            entity.EmployeeId = dto.EmployeeId;
            entity.BonusAmount = dto.BonusAmount;
            entity.BonusReason = dto.BonusReason;
            entity.BonusLetterPath = dto.BonusLetterPath ?? entity.BonusLetterPath;
            entity.BonusDate = dto.BonusDate;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new BonusDto
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                BonusAmount = entity.BonusAmount,
                BonusReason = entity.BonusReason,
                BonusLetterPath = entity.BonusLetterPath,
                BonusDate = entity.BonusDate
            };
        }

        public async Task<bool> DeleteBonusAsync(Guid id)
        {
            var entity = await _context.Set<ClientHRM.API.Data.Bonus>()
                .FirstOrDefaultAsync(b => b.Id == id && b.State);
            if (entity == null) return false;
            entity.State = false;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        // Penalty Methods
        public async Task<IEnumerable<PenaltyDto>> GetPenaltiesAsync()
        {
            return await _context.Set<ClientHRM.API.Data.Penalty>()
                .Where(p => p.State)
                .Select(p => new PenaltyDto
                {
                    Id = p.Id,
                    EmployeeId = p.EmployeeId,
                    PenaltyDate = p.PenaltyDate,
                    PenaltyAmount = p.PenaltyAmount,
                    Reason = p.Reason,
                    PenaltyLetterPath = p.PenaltyLetterPath,
                    PenaltyType = p.PenaltyType,
                    PenaltyDuration = p.PenaltyDuration,
                    AppealStatus = p.AppealStatus,
                    SupportingEvidence = p.SupportingEvidence
                })
                .ToListAsync();
        }

        public async Task<PenaltyDto> GetPenaltyByIdAsync(Guid id)
        {
            var entity = await _context.Set<ClientHRM.API.Data.Penalty>()
                .FirstOrDefaultAsync(p => p.Id == id && p.State);
            if (entity == null) return null;
            return new PenaltyDto
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                PenaltyDate = entity.PenaltyDate,
                PenaltyAmount = entity.PenaltyAmount,
                Reason = entity.Reason,
                PenaltyLetterPath = entity.PenaltyLetterPath,
                PenaltyType = entity.PenaltyType,
                PenaltyDuration = entity.PenaltyDuration,
                AppealStatus = entity.AppealStatus,
                SupportingEvidence = entity.SupportingEvidence
            };
        }

        public async Task<object> SubmitPenaltyAsync(PenaltyDto penalty)
        {
            var entity = new ClientHRM.API.Data.Penalty
            {
                Id = Guid.NewGuid(),
                EmployeeId = penalty.EmployeeId,
                PenaltyDate = penalty.PenaltyDate,
                PenaltyAmount = penalty.PenaltyAmount,
                Reason = penalty.Reason,
                PenaltyLetterPath = penalty.PenaltyLetterPath,
                PenaltyType = penalty.PenaltyType,
                PenaltyDuration = penalty.PenaltyDuration,
                AppealStatus = penalty.AppealStatus,
                SupportingEvidence = penalty.SupportingEvidence,
                State = true,
                CreatedDate = DateTime.UtcNow
            };
            _context.Set<ClientHRM.API.Data.Penalty>().Add(entity);
            await _context.SaveChangesAsync();
            return new { message = "Penalty submitted successfully", Id = entity.Id };
        }

        public async Task<PenaltyDto> UpdatePenaltyAsync(Guid id, PenaltyDto dto)
        {
            var entity = await _context.Set<ClientHRM.API.Data.Penalty>()
                .FirstOrDefaultAsync(p => p.Id == id && p.State);
            if (entity == null) return null;
            entity.EmployeeId = dto.EmployeeId;
            entity.PenaltyDate = dto.PenaltyDate;
            entity.PenaltyAmount = dto.PenaltyAmount;
            entity.Reason = dto.Reason;
            entity.PenaltyLetterPath = dto.PenaltyLetterPath ?? entity.PenaltyLetterPath;
            entity.PenaltyType = dto.PenaltyType;
            entity.PenaltyDuration = dto.PenaltyDuration;
            entity.AppealStatus = dto.AppealStatus;
            entity.SupportingEvidence = dto.SupportingEvidence;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new PenaltyDto
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                PenaltyDate = entity.PenaltyDate,
                PenaltyAmount = entity.PenaltyAmount,
                Reason = entity.Reason,
                PenaltyLetterPath = entity.PenaltyLetterPath,
                PenaltyType = entity.PenaltyType,
                PenaltyDuration = entity.PenaltyDuration,
                AppealStatus = entity.AppealStatus,
                SupportingEvidence = entity.SupportingEvidence
            };
        }

        public async Task<bool> DeletePenaltyAsync(Guid id)
        {
            var entity = await _context.Set<ClientHRM.API.Data.Penalty>()
                .FirstOrDefaultAsync(p => p.Id == id && p.State);
            if (entity == null) return false;
            entity.State = false;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        // WorkingDays Methods
        public async Task<IEnumerable<WorkingDaysDto>> GetWorkingDaysAsync()
        {
            return await _context.Set<ClientHRM.API.Data.WorkingDays>()
                .Where(w => w.State)
                .Select(w => new WorkingDaysDto
                {
                    Id = w.Id,
                    EmployeeId = w.EmployeeId,
                    PayPeriod = w.PayPeriod,
                    DaysWorked = w.DaysWorked,
                    TotalWorkingDays = w.TotalWorkingDays,
                    AbsentDays = w.AbsentDays,
                    LeaveTaken = w.LeaveTaken,
                    HolidaysObserved = w.HolidaysObserved,
                    ShiftDetails = w.ShiftDetails,
                    RemoteWorkDays = w.RemoteWorkDays,
                    AttachmentsPath = w.AttachmentsPath
                })
                .ToListAsync();
        }

        public async Task<WorkingDaysDto> GetWorkingDayByIdAsync(Guid id)
        {
            var entity = await _context.Set<ClientHRM.API.Data.WorkingDays>()
                .FirstOrDefaultAsync(w => w.Id == id && w.State);
            if (entity == null) return null;
            return new WorkingDaysDto
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                PayPeriod = entity.PayPeriod,
                DaysWorked = entity.DaysWorked,
                TotalWorkingDays = entity.TotalWorkingDays,
                AbsentDays = entity.AbsentDays,
                LeaveTaken = entity.LeaveTaken,
                HolidaysObserved = entity.HolidaysObserved,
                ShiftDetails = entity.ShiftDetails,
                RemoteWorkDays = entity.RemoteWorkDays,
                AttachmentsPath = entity.AttachmentsPath
            };
        }

        public async Task<object> SubmitWorkingDaysAsync(WorkingDaysDto workingDays)
        {
            var entity = new ClientHRM.API.Data.WorkingDays
            {
                Id = Guid.NewGuid(),
                EmployeeId = workingDays.EmployeeId,
                PayPeriod = workingDays.PayPeriod,
                DaysWorked = workingDays.DaysWorked,
                TotalWorkingDays = workingDays.TotalWorkingDays,
                AbsentDays = workingDays.AbsentDays,
                LeaveTaken = workingDays.LeaveTaken,
                HolidaysObserved = workingDays.HolidaysObserved,
                ShiftDetails = workingDays.ShiftDetails,
                RemoteWorkDays = workingDays.RemoteWorkDays,
                AttachmentsPath = workingDays.AttachmentsPath,
                State = true,
                CreatedDate = DateTime.UtcNow
            };
            _context.Set<ClientHRM.API.Data.WorkingDays>().Add(entity);
            await _context.SaveChangesAsync();
            return new { message = "Working days submitted successfully", Id = entity.Id };
        }

        public async Task<WorkingDaysDto> UpdateWorkingDaysAsync(Guid id, WorkingDaysDto dto)
        {
            var entity = await _context.Set<ClientHRM.API.Data.WorkingDays>()
                .FirstOrDefaultAsync(w => w.Id == id && w.State);
            if (entity == null) return null;
            entity.EmployeeId = dto.EmployeeId;
            entity.PayPeriod = dto.PayPeriod;
            entity.DaysWorked = dto.DaysWorked;
            entity.TotalWorkingDays = dto.TotalWorkingDays;
            entity.AbsentDays = dto.AbsentDays;
            entity.LeaveTaken = dto.LeaveTaken;
            entity.HolidaysObserved = dto.HolidaysObserved;
            entity.ShiftDetails = dto.ShiftDetails;
            entity.RemoteWorkDays = dto.RemoteWorkDays;
            entity.AttachmentsPath = dto.AttachmentsPath ?? entity.AttachmentsPath;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return new WorkingDaysDto
            {
                Id = entity.Id,
                EmployeeId = entity.EmployeeId,
                PayPeriod = entity.PayPeriod,
                DaysWorked = entity.DaysWorked,
                TotalWorkingDays = entity.TotalWorkingDays,
                AbsentDays = entity.AbsentDays,
                LeaveTaken = entity.LeaveTaken,
                HolidaysObserved = entity.HolidaysObserved,
                ShiftDetails = entity.ShiftDetails,
                RemoteWorkDays = entity.RemoteWorkDays,
                AttachmentsPath = entity.AttachmentsPath
            };
        }

        public async Task<bool> DeleteWorkingDaysAsync(Guid id)
        {
            var entity = await _context.Set<ClientHRM.API.Data.WorkingDays>()
                .FirstOrDefaultAsync(w => w.Id == id && w.State);
            if (entity == null) return false;
            entity.State = false;
            entity.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        // Voucher Methods
        public async Task<List<Voucher>> GetVouchers(string type)
        {
            var query = _context.Set<ClientHRM.API.Data.Voucher>().AsQueryable();
            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(v => v.Type == type);
            }
            return await query.ToListAsync();
        }

        public async Task<Voucher> UpdateVoucherStatusAsync(int id, VoucherStatusDto status)
        {
            var voucher = await _context.Set<ClientHRM.API.Data.Voucher>().FindAsync(id);
            if (voucher == null)
            {
                throw new Exception("Voucher not found");
            }
            voucher.Status = status.Status;
            voucher.Comments = status.Comments;
            await _context.SaveChangesAsync();
            return voucher;
        }

        // Report Methods
        public async Task<object> GetEmployeeListReport()
        {
            var employees = await _context.Set<ClientHRM.API.Data.Employee>().ToListAsync();
            return new { Employees = employees };
        }

        public async Task<object> GetAttendanceReport()
        {
            var workingDays = await _context.Set<ClientHRM.API.Data.WorkingDays>().ToListAsync();
            return new { Attendance = workingDays };
        }

        public async Task<object> GetBenefitsDeductionsReport()
        {
            var earnings = await _context.Set<ClientHRM.API.Data.SalaryComponentEarning>().ToListAsync();
            var deductions = await _context.Set<ClientHRM.API.Data.SalaryComponentDeduction>().ToListAsync();
            return new { Earnings = earnings, Deductions = deductions };
        }

        public async Task<object> GetSalaryReconciliationReport()
        {
            var earnings = await _context.Set<ClientHRM.API.Data.SalaryComponentEarning>().ToListAsync();
            var deductions = await _context.Set<ClientHRM.API.Data.SalaryComponentDeduction>().ToListAsync();
            var bonuses = await _context.Set<ClientHRM.API.Data.Bonus>().ToListAsync();
            var penalties = await _context.Set<ClientHRM.API.Data.Penalty>().ToListAsync();
            return new { Earnings = earnings, Deductions = deductions, Bonuses = bonuses, Penalties = penalties };
        }

        public async Task<byte[]> GenerateReportAsync(string type, DateTime? startDate, DateTime? endDate)
        {
            // Placeholder: Implement PDF generation logic (e.g., using iText or PdfSharp)
            await Task.CompletedTask; // Simulate async operation
            return new byte[] { }; // Replace with actual PDF bytes
        }
    }
}
