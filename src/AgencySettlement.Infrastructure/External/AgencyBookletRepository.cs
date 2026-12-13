
using AgencySettlement.Application.Abstractions.External;
using AgencySettlement.Domain.Entities;
using AgencySettlement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace AgencySettlement.Infrastructure.Persistence.Repositories;

public class AgencyBookletRepository : IAgencyBookletRepository
{
    private readonly AgencySettlementDbContext _context;

    public AgencyBookletRepository(AgencySettlementDbContext context)
    {
        _context = context;
    }

    public async Task<AgencyBookletSaveResult> UpsertAsync(
        AgencyBooklet entity,
        CancellationToken cancellationToken)
    {
        await using var transaction = await _context.Database
            .BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        var existing = await _context.AgencyBooklets
            .Include(x => x.Items)
            .FirstOrDefaultAsync(
                x => x.AgencyId == entity.AgencyId
                     && x.PersianExecutionDate == entity.PersianExecutionDate
                     && x.ActiveRangeNumber == entity.ActiveRangeNumber,
                cancellationToken);

        // رکورد جدید است
        if (existing == null)
        {
            await _context.AgencyBooklets.AddAsync(
                entity,
                cancellationToken);

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return new AgencyBookletSaveResult(
                Id: entity.Id,
                ItemsCount: entity.Items.Count,
                AlreadyExists: false,
                Updated: true
            );
        }

        // اطلاعات دقیقاً مشابه اطلاعات قبلی است
        if (AreItemsEqual(existing.Items, entity.Items))
        {
            await transaction.CommitAsync(cancellationToken);

            return new AgencyBookletSaveResult(
                Id: existing.Id,
                ItemsCount: existing.Items.Count,
                AlreadyExists: true,
                Updated: false
            );
        }

        // اطلاعات متفاوت است؛ آیتم‌های قبلی حذف و آیتم‌های جدید جایگزین می‌شوند
        _context.AgencyBookletItems.RemoveRange(existing.Items);

        existing.Items.Clear();

        foreach (var item in entity.Items)
        {
            existing.Items.Add(new AgencyBookletItem
            {
                EducationalLevelId = item.EducationalLevelId,
                StudyFieldId = item.StudyFieldId,
                PackageId = item.PackageId,
                WebsiteRegistrationCount = item.WebsiteRegistrationCount,
                FreeBookletCount = item.FreeBookletCount,
                HekmatBookletCount = item.HekmatBookletCount,
                RialScholarshipBookletCount = item.RialScholarshipBookletCount,
                FreeScholarshipBookletCount = item.FreeScholarshipBookletCount,
                TotalBookletCount = item.TotalBookletCount
            });
        }

        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return new AgencyBookletSaveResult(
            Id: existing.Id,
            ItemsCount: existing.Items.Count,
            AlreadyExists: false,
            Updated: true
        );
    }

    private static bool AreItemsEqual(
        ICollection<AgencyBookletItem> existingItems,
        ICollection<AgencyBookletItem> newItems)
    {
        if (existingItems.Count != newItems.Count)
            return false;

        var oldItems = existingItems
            .OrderBy(x => x.EducationalLevelId)
            .ThenBy(x => x.StudyFieldId)
            .ThenBy(x => x.PackageId)
            .ToList();

        var requestedItems = newItems
            .OrderBy(x => x.EducationalLevelId)
            .ThenBy(x => x.StudyFieldId)
            .ThenBy(x => x.PackageId)
            .ToList();

        for (var i = 0; i < oldItems.Count; i++)
        {
            var oldItem = oldItems[i];
            var newItem = requestedItems[i];

            if (oldItem.EducationalLevelId != newItem.EducationalLevelId ||
                oldItem.StudyFieldId != newItem.StudyFieldId ||
                oldItem.PackageId != newItem.PackageId ||
                oldItem.WebsiteRegistrationCount != newItem.WebsiteRegistrationCount ||
                oldItem.FreeBookletCount != newItem.FreeBookletCount ||
                oldItem.HekmatBookletCount != newItem.HekmatBookletCount ||
                oldItem.RialScholarshipBookletCount != newItem.RialScholarshipBookletCount ||
                oldItem.FreeScholarshipBookletCount != newItem.FreeScholarshipBookletCount ||
                oldItem.TotalBookletCount != newItem.TotalBookletCount)
            {
                return false;
            }
        }

        return true;
    }
}
