using AgencySettlement.Application.Abstractions.External;
using AgencySettlement.Domain.Entities;

using AgencySettlement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AgencySettlement.Infrastructure.Persistence.Repositories
{
    public sealed class ExternalExamRecordRepository
    : IExternalExamRecordRepository
    {
        private readonly AgencySettlementDbContext _db;

        public ExternalExamRecordRepository(
            AgencySettlementDbContext db)
        {
            _db = db;
        }

        public async Task<List<ExternalExamRecord>> GetByCandidateExamIdsAsync(
       List<long> candidateExamIds,
       CancellationToken cancellationToken)
        {
            return await _db.ExternalExamRecords
                .Where(x => candidateExamIds.Contains(x.CandidateExamId))
                .ToListAsync(cancellationToken);
        }


        public async Task AddRangeAsync(
            List<ExternalExamRecord> records,
            CancellationToken cancellationToken)
        {
            await _db.ExternalExamRecords.AddRangeAsync(
                records,
                cancellationToken);
        }

        public async Task SaveChangesAsync(
            CancellationToken cancellationToken)
        {
            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task<List<ExternalExamRecord>> GetByAgencyAndYearAsync(
         int agencyId,
         int yearId,
         string persianExecutionDate,
         int registrationOrder,
         CancellationToken cancellationToken)
        {
            return await _db.ExternalExamRecords
                .AsNoTracking()
                .Where(x =>
                    x.AgencyId == agencyId &&
                    x.YearId == yearId &&
                    x.PersianExecutionDate == persianExecutionDate && registrationOrder == x.RegistrationOrder)
                .ToListAsync(cancellationToken);
        }

        public async Task AddHistoryRangeAsync(
    List<ExternalExamRecordHistory> histories,
    CancellationToken cancellationToken)
        {
            await _db.ExternalExamRecordHistories.AddRangeAsync(
                histories,
                cancellationToken);
        }

        public async Task<List<ExternalExamRecord>> GetForMonthlyCalculationAsync(
    int yearId,
    string month,
    CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(month))
            {
                throw new ArgumentException(
                    "تاریخ الزامی است.",
                    nameof(month));
            }

            return await _db.ExternalExamRecords
                .AsNoTracking()
                .Where(x =>
                    x.YearId == yearId &&
                    x.PersianExecutionDate == month)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<ExternalExamRecord>> GetByAgencyYearAndExecutionDateAsync(
    int agencyId,
    int yearId,
    string persianExecutionDate,
    CancellationToken cancellationToken)
        {
            return await _db.ExternalExamRecords
                .Where(x =>
                    x.AgencyId == agencyId &&
                    x.YearId == yearId &&
                    x.PersianExecutionDate == persianExecutionDate)
                .ToListAsync(cancellationToken);
        }

        public Task RemoveRangeAsync(
            List<ExternalExamRecord> records,
            CancellationToken cancellationToken)
        {
            _db.ExternalExamRecords.RemoveRange(records);
            return Task.CompletedTask;
        }
    }
}