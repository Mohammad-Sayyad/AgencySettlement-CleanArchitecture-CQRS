using AgencySettlement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgencySettlement.Application.Abstractions.External
{
    public interface IExternalExamRecordRepository
    {
        Task<List<ExternalExamRecord>> GetByCandidateExamIdsAsync(
            List<long> candidateExamIds,
            CancellationToken cancellationToken);

        Task AddRangeAsync(
            List<ExternalExamRecord> records,
            CancellationToken cancellationToken);

        Task AddHistoryRangeAsync(
            List<ExternalExamRecordHistory> histories,
            CancellationToken cancellationToken);

        Task SaveChangesAsync(
            CancellationToken cancellationToken);

        Task<List<ExternalExamRecord>> GetByAgencyAndYearAsync(
            int agencyId,
            int yearId,
            string persianExecutionDate,
            int registrationOrder,
            CancellationToken cancellationToken);

        Task<List<ExternalExamRecord>> GetForMonthlyCalculationAsync(
     int yearId,
     string month,
     CancellationToken cancellationToken);

        Task<List<ExternalExamRecord>> GetByAgencyYearAndExecutionDateAsync(
    int agencyId,
    int yearId,
    string persianExecutionDate,
    CancellationToken cancellationToken);

        Task RemoveRangeAsync(
            List<ExternalExamRecord> records,
            CancellationToken cancellationToken);
    }
}

