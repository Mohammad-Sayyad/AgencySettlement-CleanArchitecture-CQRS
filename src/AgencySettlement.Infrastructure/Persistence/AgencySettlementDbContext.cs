using AgencySettlement.Domain;
using AgencySettlement.Domain.Entities;
using AgencySettlement.Domain.Entities.SingleLesson;
using Microsoft.EntityFrameworkCore;

namespace AgencySettlement.Infrastructure.Persistence;

public sealed class AgencySettlementDbContext(DbContextOptions<AgencySettlementDbContext> options) : DbContext(options)
{
    public DbSet<StageType> StageTypes { get; set; }
    public DbSet<EducationalLevel> EducationalLevels { get; set; }
    public DbSet<StudyField> StudyFields { get; set; }
    public DbSet<State> States { get; set; }
    public DbSet<Region> Regions { get; set; }
    public DbSet<RegistrationPlan> RegistrationPlans { get; set; }
    public DbSet<YearType> YearTypes { get; set; }
    public DbSet<ExamPhase> ExamPhases { get; set; }
    public DbSet<ExamMode> ExamModes { get; set; }
    public DbSet<Package> Packages { get; set; }
    public DbSet<Agency> Agencies { get; set; }
    public DbSet<Price> Prices { get; set; }
    public DbSet<Percent> Percents { get; set; }
    public DbSet<Settlement> Settlements { get; set; }
    public DbSet<ExternalExamRecord> ExternalExamRecords { get; set; }
    public DbSet<SettlementHistory> SettlementHistories { get; set; }
    public DbSet<ExamBooklet> ExamBooklets { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<ExamDate> ExamDates { get; set; }
    public DbSet<ExamDateRange> ExamDateRanges { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<SettlementItem> SettlementItems { get; set; }
    public DbSet<SettlementPaymentPeriod> SettlementPaymentPeriods { get; set; }
    public DbSet<SettlementPayment> SettlementPayments { get; set; }
    public DbSet<SettlementOrder> SettlementOrders { get; set; }
    public DbSet<SettlementOrderItem> SettlementOrderItems { get; set; }
    public DbSet<AgencyBooklet> AgencyBooklets => Set<AgencyBooklet>();

    public DbSet<AgencyBookletItem> AgencyBookletItems => Set<AgencyBookletItem>();
    public DbSet<ExternalExamRecordHistory> ExternalExamRecordHistories
        => Set<ExternalExamRecordHistory>();

    public DbSet<SettlementFirstOrder> SettlementFirstOrders
        => Set<SettlementFirstOrder>();

    public DbSet<SettlementFirstOrderItem> SettlementFirstOrderItems
        => Set<SettlementFirstOrderItem>();

    public DbSet<SettlementFirstOrderPayment> SettlementFirstOrderPayments
        => Set<SettlementFirstOrderPayment>();

    public DbSet<SingleLessonExternalInput> SingleLessonExternalInputs
    => Set<SingleLessonExternalInput>();

    public DbSet<SingleLessonExternalInputHistory> SingleLessonExternalInputHistories
        => Set<SingleLessonExternalInputHistory>();

    public DbSet<SingleLessonPrice> SingleLessonPrices => Set<SingleLessonPrice>();
    public DbSet<SingleLessonPercent> SingleLessonPercents => Set<SingleLessonPercent>();
    public DbSet<SingleLessonSettlement> SingleLessonSettlements => Set<SingleLessonSettlement>();
    public DbSet<SingleLessonSettlementItem> SingleLessonSettlementItems => Set<SingleLessonSettlementItem>();
    public DbSet<SingleLessonSettlementHistory> SingleLessonSettlementHistories => Set<SingleLessonSettlementHistory>();

    public DbSet<SingleLessons> SingleLessons => Set<SingleLessons>();
    //protected override void OnModelCreating(ModelBuilder modelBuilder) =>
    //    modelBuilder.ApplyConfigurationsFromAssembly(typeof(AgencySettlementDbContext).Assembly);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AgencySettlementDbContext).Assembly);
    }
}
