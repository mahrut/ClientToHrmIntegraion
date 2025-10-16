using Microsoft.EntityFrameworkCore;

namespace ClientHRM.API.Data
{
    public class HrmDbContext : DbContext
    {
        public HrmDbContext(DbContextOptions<HrmDbContext> options) : base(options) { }

        // DbSet properties for entities defined in Entities.cs
        public DbSet<EmployeeMaster> Employee { get; set; }
        public DbSet<Termination> Terminations { get; set; }
        public DbSet<Recruitment> Recruitments { get; set; }
        public DbSet<Overtime> Overtimes { get; set; }
        public DbSet<EmployeePromotionDemotion> Promotions { get; set; }
        public DbSet<SalaryComponentEarning> Earnings { get; set; }
        public DbSet<SalaryComponentDeduction> Deductions { get; set; }
        public DbSet<Bonus> Bonuses { get; set; }
        public DbSet<Penalty> Penalties { get; set; }
        public DbSet<WorkingDays> WorkingDays { get; set; }
        public DbSet<Voucher> Vouchers { get; set; }
        // Note: OvertimeMaster and Employee are not included as they are not referenced in the original DbContext

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuration for EmployeeMaster
            modelBuilder.Entity<EmployeeMaster>(entity =>
            {
                entity.ToTable("EmployeeMaster");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
                entity.Property(e => e.EmployeeID).HasColumnName("EmployeeID").HasColumnType("nchar(20)");
                entity.Property(e => e.EmployeeName).HasColumnName("EmployeeName").HasColumnType("nchar(40)");
                entity.Property(e => e.EmployeeDesignationID).HasColumnName("EmployeeDesignationID");
                entity.Property(e => e.EmployeeLedgerID).HasColumnName("EmployeeLedgerID").HasColumnType("nchar(15)");
                entity.Property(e => e.EmployeeBranch).HasColumnName("EmployeeBranch").HasColumnType("nchar(15)");
                entity.Property(e => e.RecruitmentModeID).HasColumnName("RecruitmentModeID").HasColumnType("int"); // Matches int type
                entity.Property(e => e.EmployeeCategoryID).HasColumnName("EmployeeCategoryID").HasColumnType("int");
                entity.Property(e => e.Country).HasColumnName("Country").HasColumnType("nchar(30)");
                entity.Property(e => e.Region).HasColumnName("Region").HasColumnType("nchar(30)");
                entity.Property(e => e.City).HasColumnName("City").HasColumnType("nchar(30)");
                entity.Property(e => e.Woreda).HasColumnName("Woreda").HasColumnType("nchar(30)");
                entity.Property(e => e.HouseNo).HasColumnName("HouseNo").HasColumnType("nchar(30)");
                entity.Property(e => e.MobilePersonal).HasColumnName("MobilePersonal").HasColumnType("nchar(20)");
                entity.Property(e => e.MobileEmergency).HasColumnName("MobileEmergency").HasColumnType("nchar(20)");
                entity.Property(e => e.employeeFingurePrintId).HasColumnName("employeeFingurePrintId").HasColumnType("int"); // Matches int type
                entity.Property(e => e.shiftId).HasColumnName("shiftId").HasColumnType("int"); // Matches int type
                entity.Property(e => e.registrationdate).HasColumnName("registrationdate");
                entity.Property(e => e.employementdate).HasColumnName("employementdate");
                entity.Property(e => e.isActive).HasColumnName("isActive").HasColumnType("int"); // Matches int type
            });

            // Configuration for SalaryComponentEarning
            modelBuilder.Entity<SalaryComponentEarning>(entity =>
            {
                entity.ToTable("SalaryComponentEarning");
                entity.HasKey(e => e.id);
                entity.Property(e => e.id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.descreption).HasColumnName("descreption").IsRequired().HasMaxLength(50);
                entity.Property(e => e.TaxType).HasColumnName("TaxType").HasMaxLength(25).IsRequired();
                entity.Property(e => e.taxablePartFormula).HasColumnName("taxablePartFormula").HasColumnType("int"); // Matches int type
                entity.Property(e => e.isBasic).HasColumnName("isBasic").HasColumnType("int"); // Matches int type
            });

            // Configuration for SalaryComponentDeduction
            modelBuilder.Entity<SalaryComponentDeduction>(entity =>
            {
                entity.ToTable("salaryComponentDeduction");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("id").ValueGeneratedOnAdd();
                entity.Property(e => e.descreption).HasColumnName("descreption").HasColumnType("nchar(50)").IsRequired();
                entity.Property(e => e.isIncomeTax).HasColumnName("isIncomeTax").HasColumnType("int").IsRequired(); // Matches int type
                entity.Property(e => e.isPension).HasColumnName("isPension").HasColumnType("int"); // Matches int type
                entity.Property(e => e.isComputed).HasColumnName("isComputed").HasColumnType("int").IsRequired(); // Matches int type
                entity.Property(e => e.basicSalaryPercentage).HasColumnName("basicSalaryPercentage").HasColumnType("float").IsRequired(); // Matches float type
                entity.Property(e => e.isManual).HasColumnName("isManual").HasColumnType("int").IsRequired(); // Matches int type
                entity.Property(e => e.isDeductionFromStaff).HasColumnName("isDeductionFromStaff").HasColumnType("int"); // Matches int type
            });

            // Configuration for Termination
            modelBuilder.Entity<Termination>(entity =>
            {
                entity.ToTable("Termination");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
                entity.Property(e => e.EmployeeId).HasColumnName("EmployeeId").IsRequired();
                entity.Property(e => e.FullName).HasColumnName("FullName").HasColumnType("nchar(40)").IsRequired();
                entity.Property(e => e.TerminationDate).HasColumnName("TerminationDate").IsRequired();
                entity.Property(e => e.Reason).HasColumnName("Reason").HasColumnType("nchar(100)");
                entity.Property(e => e.LastWorkingDay).HasColumnName("LastWorkingDay").IsRequired();
                entity.Property(e => e.NoticePeriodServed).HasColumnName("NoticePeriodServed").HasColumnType("nchar(50)");
                entity.Property(e => e.SeverancePay).HasColumnName("SeverancePay");
                entity.Property(e => e.UnusedLeaveBalance).HasColumnName("UnusedLeaveBalance");
                entity.Property(e => e.OutstandingDues).HasColumnName("OutstandingDues");
                entity.Property(e => e.BenefitsTerminationDetails).HasColumnName("BenefitsTerminationDetails").HasColumnType("nchar(100)");
                entity.Property(e => e.RehireEligibility).HasColumnName("RehireEligibility");
                entity.Property(e => e.TerminationLetterPath).HasColumnName("TerminationLetterPath").HasColumnType("nchar(200)");
                entity.Property(e => e.State).HasColumnName("State").IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate").IsRequired();
                entity.Property(e => e.UpdatedDate).HasColumnName("UpdatedDate");
            });

            // Configuration for Recruitment
            modelBuilder.Entity<Recruitment>(entity =>
            {
                entity.ToTable("Recruitment");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
                entity.Property(e => e.FullName).HasColumnName("FullName").HasColumnType("nchar(40)").IsRequired();
                entity.Property(e => e.JobTitle).HasColumnName("JobTitle").HasColumnType("nchar(50)").IsRequired();
                entity.Property(e => e.Department).HasColumnName("Department").HasColumnType("nchar(50)");
                entity.Property(e => e.StartDate).HasColumnName("StartDate").IsRequired();
                entity.Property(e => e.Salary).HasColumnName("Salary").IsRequired();
                entity.Property(e => e.RecruitmentLetterPath).HasColumnName("RecruitmentLetterPath").HasColumnType("nchar(200)");
                entity.Property(e => e.DateOfBirth).HasColumnName("DateOfBirth");
                entity.Property(e => e.ContactInformation).HasColumnName("ContactInformation").HasColumnType("nchar(100)");
                entity.Property(e => e.EmploymentType).HasColumnName("EmploymentType").HasColumnType("nchar(50)");
                entity.Property(e => e.ProbationPeriod).HasColumnName("ProbationPeriod").HasColumnType("nchar(50)");
                entity.Property(e => e.ReportingManager).HasColumnName("ReportingManager").HasColumnType("nchar(40)");
                entity.Property(e => e.Qualifications).HasColumnName("Qualifications").HasColumnType("nchar(200)");
                entity.Property(e => e.BankDetails).HasColumnName("BankDetails").HasColumnType("nchar(100)");
                entity.Property(e => e.TaxId).HasColumnName("TaxId").HasColumnType("nchar(50)");
                entity.Property(e => e.EmergencyContact).HasColumnName("EmergencyContact").HasColumnType("nchar(100)");
                entity.Property(e => e.State).HasColumnName("State").IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate").IsRequired();
                entity.Property(e => e.UpdatedDate).HasColumnName("UpdatedDate");
            });

            // Configuration for Overtime
            modelBuilder.Entity<Overtime>(entity =>
            {
                entity.ToTable("Overtime");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
                entity.Property(e => e.EmployeeId).HasColumnName("EmployeeId").IsRequired();
                entity.Property(e => e.OvertimeDate).HasColumnName("OvertimeDate").IsRequired();
                entity.Property(e => e.OvertimeHours).HasColumnName("OvertimeHours").IsRequired();
                entity.Property(e => e.OvertimeRate).HasColumnName("OvertimeRate").IsRequired();
                entity.Property(e => e.OvertimeType).HasColumnName("OvertimeType").HasColumnType("nchar(50)");
                entity.Property(e => e.ApprovalStatus).HasColumnName("ApprovalStatus").HasColumnType("nchar(50)");
                entity.Property(e => e.TotalOvertimePay).HasColumnName("TotalOvertimePay");
                entity.Property(e => e.AttachmentsPath).HasColumnName("AttachmentsPath").HasColumnType("nchar(200)");
                entity.Property(e => e.State).HasColumnName("State").IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate").IsRequired();
                entity.Property(e => e.UpdatedDate).HasColumnName("UpdatedDate");
            });

            // Configuration for EmployeePromotionDemotion
            modelBuilder.Entity<EmployeePromotionDemotion>(entity =>
            {
                entity.ToTable("EmployeePromotionDemotion");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
                entity.Property(e => e.EmployeeID).HasColumnName("EmployeeID").HasColumnType("nchar(20)").IsRequired(); // Matches string type
                entity.Property(e => e.FromDesignationID).HasColumnName("FromDesignationID").IsRequired();
                entity.Property(e => e.ToDesignationID).HasColumnName("ToDesignationID").IsRequired();
                entity.Property(e => e.Date).HasColumnName("Date").IsRequired();
                entity.Property(e => e.PromotionLetterPath).HasColumnName("PromotionLetterPath").HasColumnType("nchar(200)");
                entity.Property(e => e.State).HasColumnName("State").IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate").IsRequired();
                entity.Property(e => e.UpdatedDate).HasColumnName("UpdatedDate");
            });

            // Configuration for Bonus
            modelBuilder.Entity<Bonus>(entity =>
            {
                entity.ToTable("Bonus");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
                entity.Property(e => e.EmployeeId).HasColumnName("EmployeeId").IsRequired();
                entity.Property(e => e.BonusAmount).HasColumnName("BonusAmount").IsRequired();
                entity.Property(e => e.BonusReason).HasColumnName("BonusReason").HasColumnType("nchar(100)");
                entity.Property(e => e.BonusLetterPath).HasColumnName("BonusLetterPath").HasColumnType("nchar(200)");
                entity.Property(e => e.BonusDate).HasColumnName("BonusDate");
                entity.Property(e => e.State).HasColumnName("State").IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate").IsRequired();
                entity.Property(e => e.UpdatedDate).HasColumnName("UpdatedDate");
            });

            // Configuration for Penalty
            modelBuilder.Entity<Penalty>(entity =>
            {
                entity.ToTable("Penalty");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
                entity.Property(e => e.EmployeeId).HasColumnName("EmployeeId").IsRequired();
                entity.Property(e => e.PenaltyDate).HasColumnName("PenaltyDate").IsRequired();
                entity.Property(e => e.PenaltyAmount).HasColumnName("PenaltyAmount").IsRequired();
                entity.Property(e => e.Reason).HasColumnName("Reason").HasColumnType("nchar(100)");
                entity.Property(e => e.PenaltyLetterPath).HasColumnName("PenaltyLetterPath").HasColumnType("nchar(200)");
                entity.Property(e => e.PenaltyType).HasColumnName("PenaltyType").HasColumnType("nchar(50)");
                entity.Property(e => e.PenaltyDuration).HasColumnName("PenaltyDuration").HasColumnType("nchar(50)");
                entity.Property(e => e.AppealStatus).HasColumnName("AppealStatus").HasColumnType("nchar(50)");
                entity.Property(e => e.SupportingEvidence).HasColumnName("SupportingEvidence").HasColumnType("nchar(200)");
                entity.Property(e => e.State).HasColumnName("State").IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate").IsRequired();
                entity.Property(e => e.UpdatedDate).HasColumnName("UpdatedDate");
            });

            // Configuration for WorkingDays
            modelBuilder.Entity<WorkingDays>(entity =>
            {
                entity.ToTable("WorkingDays");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
                entity.Property(e => e.EmployeeId).HasColumnName("EmployeeId").IsRequired();
                entity.Property(e => e.PayPeriod).HasColumnName("PayPeriod").HasColumnType("nchar(50)").IsRequired();
                entity.Property(e => e.DaysWorked).HasColumnName("DaysWorked").IsRequired();
                entity.Property(e => e.TotalWorkingDays).HasColumnName("TotalWorkingDays");
                entity.Property(e => e.AbsentDays).HasColumnName("AbsentDays");
                entity.Property(e => e.LeaveTaken).HasColumnName("LeaveTaken");
                entity.Property(e => e.HolidaysObserved).HasColumnName("HolidaysObserved");
                entity.Property(e => e.ShiftDetails).HasColumnName("ShiftDetails").HasColumnType("nchar(100)");
                entity.Property(e => e.RemoteWorkDays).HasColumnName("RemoteWorkDays");
                entity.Property(e => e.AttachmentsPath).HasColumnName("AttachmentsPath").HasColumnType("nchar(200)");
                entity.Property(e => e.State).HasColumnName("State").IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate").IsRequired();
                entity.Property(e => e.UpdatedDate).HasColumnName("UpdatedDate");
            });

            // Configuration for Voucher
            modelBuilder.Entity<Voucher>(entity =>
            {
                entity.ToTable("Voucher");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).HasColumnName("ID").ValueGeneratedOnAdd();
                entity.Property(e => e.Type).HasColumnName("Type").HasColumnType("nchar(50)").IsRequired();
                entity.Property(e => e.Status).HasColumnName("Status").HasColumnType("nchar(50)").IsRequired();
                entity.Property(e => e.Comments).HasColumnName("Comments").HasColumnType("nchar(200)");
                entity.Property(e => e.State).HasColumnName("State").IsRequired();
                entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate").IsRequired();
                entity.Property(e => e.UpdatedDate).HasColumnName("UpdatedDate");
            });
        }
    }
}