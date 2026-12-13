
using AgencySettlement.Application.DTOs;

namespace AgencySettlement.Application.Abstractions.External;

public interface IAgencyExamBookletRepository
{
    Task<AgencyExamBookletData?> GetBookletDataAsync(
    int agencyId,
    string persianExecutionDate,
    int yearId,
    CancellationToken cancellationToken);
}
