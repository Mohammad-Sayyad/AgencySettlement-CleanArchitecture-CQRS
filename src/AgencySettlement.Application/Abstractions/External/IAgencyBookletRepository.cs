using AgencySettlement.Domain.Entities;

namespace AgencySettlement.Application.Abstractions.External
{
    public interface IAgencyBookletRepository
    {
        Task<AgencyBookletSaveResult> UpsertAsync(
            AgencyBooklet entity,
            CancellationToken cancellationToken);
    }

    public record AgencyBookletSaveResult
    (
        long Id,
        int ItemsCount,
        bool AlreadyExists,
        bool Updated
    );
}