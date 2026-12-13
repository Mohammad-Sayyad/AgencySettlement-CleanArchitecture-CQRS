
using AgencySettlement.Application.Abstractions.External;
using AgencySettlement.Application.DTOs;
using AgencySettlement.Application.DTOs.ExternalDtos;
using MediatR;

namespace AgencySettlement.Application.ExternalExamsFeatures.Queris.GetAgencyExamBookletsQuerys;

public sealed class GetAgencyExamBookletsQueryHandler
    : IRequestHandler<GetAgencyExamBookletsQuery, AgencyExamBookletDto?>
{
    private readonly IAgencyExamBookletRepository _repository;

    public GetAgencyExamBookletsQueryHandler(
        IAgencyExamBookletRepository repository)
    {
        _repository = repository;
    }

    public async Task<AgencyExamBookletDto?> Handle(
        GetAgencyExamBookletsQuery request,
        CancellationToken cancellationToken)
    {
        var data = await _repository.GetBookletDataAsync(
            request.AgencyId,
            request.PersianExecutionDate,
            request.YearId,
            cancellationToken);

        if (data is null)
            return null;

        var result = new AgencyExamBookletDto
        {
            AgencyId = data.AgencyId,
            PersianExecutionDate = data.PersianExecutionDate,

            IsActive = data.IsActive,
            ActiveRangeNumber = data.ActiveRangeNumber,

            StartDate = data.StartDate,
            EndDate = data.EndDate,

            Ranges = data.Ranges,
            Message = data.Message,

            // بازه اول در ادامه از اطلاعات خام محاسبه می‌شود.
            Range1Items = new List<AgencyExamBookletGroupDto>(),

            // بازه دوم از اطلاعات ذخیره‌شده خوانده می‌شود.
            Range2Items = data.Range2Items
                .Select(x => new AgencyExamBookletGroupDto
                {
                    EducationalLevelId = x.EducationalLevelId,
                    StudyFieldId = x.StudyFieldId,
                    PackageId = x.PackageId,

                    WebsiteRegistrationCount = x.WebsiteRegistrationCount,

                    FreeBookletCount = x.FreeBookletCount,
                    HekmatBookletCount = x.HekmatBookletCount,
                    RialScholarshipBookletCount = x.RialScholarshipBookletCount,
                    FreeScholarshipBookletCount = x.FreeScholarshipBookletCount,

                    TotalBookletCount = x.TotalBookletCount
                })
                .ToList(),

            // سفارش‌های ذخیره‌شده
            OrderedItems = data.OrderedItems
                .Select(x => new AgencyBookletOrderedItemDto
                {
                    EducationalLevelId = x.EducationalLevelId,
                    StudyFieldId = x.StudyFieldId,
                    PackageId = x.PackageId,

                    WebsiteRegistrationCount = x.WebsiteRegistrationCount,

                    FreeBookletCount = x.FreeBookletCount,
                    HekmatBookletCount = x.HekmatBookletCount,
                    RialScholarshipBookletCount = x.RialScholarshipBookletCount,
                    FreeScholarshipBookletCount = x.FreeScholarshipBookletCount,

                    TotalBookletCount = x.TotalBookletCount
                })
                .ToList()
        };

        // محاسبه بازه اول از اطلاعات خام ExternalExamRecords
        result.Range1Items = CalculateItems(
            data.Range1Items,
            data.FreeQuotaCount);

        // بازه دوم از قبل در AgencyBookletItems محاسبه و ذخیره شده است.
        // بنابراین محاسبه مجدد انجام نمی‌شود.

        // مجموع ثبت‌نامی‌های هر دو بازه
        result.TotalBookletCount =
            result.Range1Items.Sum(x => x.TotalBookletCount) +
            result.Range2Items.Sum(x => x.TotalBookletCount);

        return result;
    }

    private static List<AgencyExamBookletGroupDto> CalculateItems(
        List<AgencyExamBookletGroupData> groups,
        int freeQuotaCount)
    {
        var remainingFreeQuota = Math.Max(0, freeQuotaCount);

        var items = new List<AgencyExamBookletGroupDto>();

        foreach (var group in groups
                     .OrderBy(x => x.EducationalLevelId)
                     .ThenBy(x => x.StudyFieldId)
                     .ThenBy(x => x.PackageId))
        {
            // پلن ۱ - ثبت‌نام آزاد
            var freeCount = group.Plan1Count;

            // پلن ۲ - ثبت‌نام حکمت
            var hekmatCount = group.Plan2Count;

            // پلن ۵ - بورسیه رایگان
            var freeScholarshipCount = Math.Min(
                group.Plan5Count,
                remainingFreeQuota);

            remainingFreeQuota -= freeScholarshipCount;

            // باقی‌مانده پلن ۵ - بورسیه ریالی
            var remainingPlan5Count =
                group.Plan5Count - freeScholarshipCount;

            // پلن ۳ + باقی‌مانده پلن ۵
            var rialScholarshipCount =
                group.Plan3Count + remainingPlan5Count;

            // پلن ۸ - ثبت‌نام سایت
            var websiteRegistrationCount = group.Plan8Count;

            var totalCount =
                freeCount +
                hekmatCount +
                freeScholarshipCount +
                rialScholarshipCount +
                websiteRegistrationCount;

            items.Add(new AgencyExamBookletGroupDto
            {
                EducationalLevelId = group.EducationalLevelId,
                StudyFieldId = group.StudyFieldId,
                PackageId = group.PackageId,

                FreeBookletCount = freeCount,
                HekmatBookletCount = hekmatCount,
                RialScholarshipBookletCount = rialScholarshipCount,
                FreeScholarshipBookletCount = freeScholarshipCount,

                WebsiteRegistrationCount = websiteRegistrationCount,

                TotalBookletCount = totalCount
            });
        }

        return items;
    }
}
