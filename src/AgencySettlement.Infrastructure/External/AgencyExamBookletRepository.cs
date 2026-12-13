
//using AgencySettlement.Application.Abstractions.External;
//using AgencySettlement.Application.DTOs;
//using AgencySettlement.Infrastructure.Persistence;
//using Microsoft.EntityFrameworkCore;
//using System.Globalization;

//namespace AgencySettlement.Infrastructure.External;

//public sealed class AgencyExamBookletRepository : IAgencyExamBookletRepository
//{
//    private readonly AgencySettlementDbContext _db;

//    public AgencyExamBookletRepository(AgencySettlementDbContext db)
//    {
//        _db = db;
//    }

//    public async Task<AgencyExamBookletData?> GetBookletDataAsync(
//        int agencyId,
//        string persianExecutionDate,
//        int yearId,
//        CancellationToken cancellationToken)
//    {
//        var agency = await _db.Agencies
//            .AsNoTracking()
//            .Where(x => x.Id == agencyId)
//            .Select(x => new
//            {
//                x.Id,
//                x.FreeQuotaCount
//            })
//            .FirstOrDefaultAsync(cancellationToken);

//        if (agency is null)
//            return null;

//        var today = GetTodayPersianDate();

//        // دریافت بازه‌های تاریخ آزمون
//        var ranges = await (
//            from examDate in _db.ExamDates.AsNoTracking()
//            join range in _db.ExamDateRanges.AsNoTracking()
//                on examDate.Id equals range.ExamDateId
//            where examDate.PersianDate == persianExecutionDate
//                  && examDate.YearId == yearId
//            orderby range.StartPersianDate
//            select new
//            {
//                range.StartPersianDate,
//                range.EndPersianDate
//            }
//        ).ToListAsync(cancellationToken);

//        // شماره‌گذاری بازه‌ها
//        var rangeDtos = ranges
//            .Select((range, index) => new ExamDateRangeDto
//            {
//                RangeNumber = index + 1,
//                StartDate = range.StartPersianDate,
//                EndDate = range.EndPersianDate,
//                IsActive =
//                    string.CompareOrdinal(range.StartPersianDate, today) <= 0 &&
//                    string.CompareOrdinal(range.EndPersianDate, today) >= 0
//            })
//            .ToList();

//        var activeRanges = rangeDtos
//            .Where(x => x.IsActive)
//            .ToList();

//        var activeRange = activeRanges.Count == 1
//            ? activeRanges[0]
//            : null;

//        string message = activeRange is not null
//            ? "بازه ثبت‌نام فعال است."
//            : GetInactiveMessage(rangeDtos, activeRanges, today);

//        // شماره بازه فعال
//        int? activeRangeNumber = activeRange?.RangeNumber;

//        /*
//         * ثبت شماره بازه برای ثبت‌نام‌هایی که هنوز بازه ندارند.
//         *
//         * اگر بازه فعال 1 باشد، NULL ها به 1 تبدیل می‌شوند.
//         * اگر بازه فعال 2 باشد، NULL ها به 2 تبدیل می‌شوند.
//         *
//         * مقادیر قبلی 1 و 2 هرگز تغییر نمی‌کنند.
//         *
//         * در صورت نبود بازه فعال، هیچ آپدیتی انجام نمی‌شود.
//         */
//        if (activeRangeNumber.HasValue)
//        {
//            await _db.ExternalExamRecords
//                .Where(x =>
//                    x.AgencyId == agencyId &&
//                    x.PersianExecutionDate == persianExecutionDate &&
//                    x.YearId == yearId &&
//                    x.ExamModeId == 0 &&
//                    x.OrderedRangeNumber == null &&
//                    (x.RegistrationPlanId == 1 ||
//                     x.RegistrationPlanId == 2 ||
//                     x.RegistrationPlanId == 3 ||
//                     x.RegistrationPlanId == 5 ||
//                     x.RegistrationPlanId == 8))
//                .ExecuteUpdateAsync(
//                    setters => setters.SetProperty(
//                        x => x.OrderedRangeNumber,
//                        activeRangeNumber.Value),
//                    cancellationToken);
//        }

//        /*
//         * دریافت ثبت‌نامی‌ها
//         *
//         * در این مرحله شماره بازه رکوردها قبلاً در دیتابیس مشخص شده است.
//         * بنابراین دیگر نیازی به جایگزینی NULL با بازه فعال در GroupBy نیست.
//         */
//        var rawItems = await _db.ExternalExamRecords
//            .AsNoTracking()
//            .Where(x =>
//                x.AgencyId == agencyId &&
//                x.PersianExecutionDate == persianExecutionDate &&
//                x.YearId == yearId &&
//                x.ExamModeId == 0 &&
//                (x.RegistrationPlanId == 1 ||
//                 x.RegistrationPlanId == 2 ||
//                 x.RegistrationPlanId == 3 ||
//                 x.RegistrationPlanId == 5 ||
//                 x.RegistrationPlanId == 8) &&
//                (x.OrderedRangeNumber == 1 ||
//                 x.OrderedRangeNumber == 2))
//            .GroupBy(x => new
//            {
//                x.OrderedRangeNumber,
//                x.EducationalLevelId,
//                x.StudyFieldId,
//                x.PackageId
//            })
//            .Select(g => new AgencyExamBookletGroupData
//            {
//                RangeNumber = g.Key.OrderedRangeNumber!.Value,

//                EducationalLevelId = g.Key.EducationalLevelId,
//                StudyFieldId = g.Key.StudyFieldId,
//                PackageId = g.Key.PackageId,

//                Plan1Count = g.Count(x => x.RegistrationPlanId == 1),
//                Plan2Count = g.Count(x => x.RegistrationPlanId == 2),
//                Plan3Count = g.Count(x => x.RegistrationPlanId == 3),
//                Plan5Count = g.Count(x => x.RegistrationPlanId == 5),
//                Plan8Count = g.Count(x => x.RegistrationPlanId == 8)
//            })
//            .OrderBy(x => x.EducationalLevelId)
//            .ThenBy(x => x.StudyFieldId)
//            .ThenBy(x => x.PackageId)
//            .ToListAsync(cancellationToken);

//        // تفکیک ثبت‌نامی‌ها بر اساس بازه
//        var range1Items = rawItems
//            .Where(x => x.RangeNumber == 1)
//            .ToList();

//        var range2Items = rawItems
//            .Where(x => x.RangeNumber == 2)
//            .ToList();

//        /*
//         * دریافت سفارش‌های ثبت‌شده از جداول جدید.
//         * هر دو بازه دریافت می‌شوند، نه فقط بازه فعال.
//         */
//        //var orderedItems = await _db.AgencyBooklets
//        //    .AsNoTracking()
//        //    .Where(x =>
//        //        x.AgencyId == agencyId &&
//        //        x.PersianExecutionDate == persianExecutionDate &&
//        //        (x.ActiveRangeNumber == 1 ||
//        //         x.ActiveRangeNumber == 2))
//        //    .SelectMany(x => x.Items.Select(item =>
//        //        new AgencyBookletOrderedItemData
//        //        {
//        //            EducationalLevelId = item.EducationalLevelId,
//        //            StudyFieldId = item.StudyFieldId,
//        //            PackageId = item.PackageId,

//        //            WebsiteRegistrationCount = item.WebsiteRegistrationCount,

//        //            FreeBookletCount = item.FreeBookletCount,
//        //            HekmatBookletCount = item.HekmatBookletCount,
//        //            RialScholarshipBookletCount = item.RialScholarshipBookletCount,
//        //            FreeScholarshipBookletCount = item.FreeScholarshipBookletCount,

//        //            TotalBookletCount = item.TotalBookletCount
//        //        }))
//        //    .OrderBy(x => x.EducationalLevelId)
//        //    .ThenBy(x => x.StudyFieldId)
//        //    .ThenBy(x => x.PackageId)
//        //    .ToListAsync(cancellationToken);

//        var orderedItems = await _db.AgencyBookletItems
//    .AsNoTracking()
//    .Where(item =>
//        item.AgencyBooklet.AgencyId == agencyId &&
//        item.AgencyBooklet.PersianExecutionDate == persianExecutionDate &&
//        (item.AgencyBooklet.ActiveRangeNumber == 1 ||
//         item.AgencyBooklet.ActiveRangeNumber == 2))
//    .OrderBy(item => item.EducationalLevelId)
//    .ThenBy(item => item.StudyFieldId)
//    .ThenBy(item => item.PackageId)
//    .Select(item => new AgencyBookletOrderedItemData
//    {
//        EducationalLevelId = item.EducationalLevelId,
//        StudyFieldId = item.StudyFieldId,
//        PackageId = item.PackageId,

//        WebsiteRegistrationCount = item.WebsiteRegistrationCount,

//        FreeBookletCount = item.FreeBookletCount,
//        HekmatBookletCount = item.HekmatBookletCount,
//        RialScholarshipBookletCount = item.RialScholarshipBookletCount,
//        FreeScholarshipBookletCount = item.FreeScholarshipBookletCount,

//        TotalBookletCount = item.TotalBookletCount
//    })
//    .ToListAsync(cancellationToken);

//        return new AgencyExamBookletData
//        {
//            AgencyId = agency.Id,
//            FreeQuotaCount = agency.FreeQuotaCount,
//            PersianExecutionDate = persianExecutionDate,

//            IsActive = activeRange is not null,
//            ActiveRangeNumber = activeRangeNumber,

//            StartDate = activeRange?.StartDate,
//            EndDate = activeRange?.EndDate,

//            Ranges = rangeDtos,
//            Message = message,

//            Range1Items = range1Items,
//            Range2Items = range2Items,
//            OrderedItems = orderedItems
//        };
//    }

//    private static string GetInactiveMessage(
//        List<ExamDateRangeDto> ranges,
//        List<ExamDateRangeDto> activeRanges,
//        string today)
//    {
//        if (activeRanges.Count > 1)
//            return "بازه‌های ثبت‌نام این تاریخ آزمون با یکدیگر هم‌پوشانی دارند.";

//        if (ranges.Count == 0)
//            return "برای این تاریخ آزمون بازه‌ای تعریف نشده است.";

//        if (ranges.All(x =>
//                string.CompareOrdinal(x.EndDate, today) < 0))
//            return "بازه ثبت‌نام این تاریخ آزمون به پایان رسیده است.";

//        if (ranges.All(x =>
//                string.CompareOrdinal(x.StartDate, today) > 0))
//            return "بازه ثبت‌نام این تاریخ آزمون هنوز شروع نشده است.";

//        return "امروز خارج از بازه‌های ثبت‌نام این تاریخ آزمون است.";
//    }

//    private static string GetTodayPersianDate()
//    {
//        var timeZone = GetIranTimeZone();

//        var iranDate = TimeZoneInfo.ConvertTime(
//            DateTimeOffset.UtcNow,
//            timeZone);

//        var calendar = new PersianCalendar();
//        var date = iranDate.DateTime;

//        return $"{calendar.GetYear(date) % 100:D2}/" +
//               $"{calendar.GetMonth(date):D2}/" +
//               $"{calendar.GetDayOfMonth(date):D2}";
//    }

//    private static TimeZoneInfo GetIranTimeZone()
//    {
//        try
//        {
//            return TimeZoneInfo.FindSystemTimeZoneById(
//                "Iran Standard Time");
//        }
//        catch (TimeZoneNotFoundException)
//        {
//            return TimeZoneInfo.FindSystemTimeZoneById(
//                "Asia/Tehran");
//        }
//    }
//}




using AgencySettlement.Application.Abstractions.External;
using AgencySettlement.Application.DTOs;
using AgencySettlement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace AgencySettlement.Infrastructure.External;

public sealed class AgencyExamBookletRepository : IAgencyExamBookletRepository
{
    private readonly AgencySettlementDbContext _db;

    public AgencyExamBookletRepository(AgencySettlementDbContext db)
    {
        _db = db;
    }

    public async Task<AgencyExamBookletData?> GetBookletDataAsync(
        int agencyId,
        string persianExecutionDate,
        int yearId,
        CancellationToken cancellationToken)
    {
        // 1. دریافت اطلاعات نمایندگی
        var agency = await _db.Agencies
            .AsNoTracking()
            .Where(x => x.Id == agencyId)
            .Select(x => new
            {
                x.Id,
                x.FreeQuotaCount
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (agency is null)
            return null;

        // 2. تاریخ امروز به شمسی
        var today = GetTodayPersianDate();

        // 3. دریافت بازه‌های تعریف‌شده برای تاریخ آزمون
        var ranges = await (
            from examDate in _db.ExamDates.AsNoTracking()
            join range in _db.ExamDateRanges.AsNoTracking()
                on examDate.Id equals range.ExamDateId
            where examDate.PersianDate == persianExecutionDate
                  && examDate.YearId == yearId
            orderby range.StartPersianDate
            select new
            {
                range.StartPersianDate,
                range.EndPersianDate
            }
        ).ToListAsync(cancellationToken);

        // 4. شماره‌گذاری بازه‌ها و تشخیص بازه فعال
        var rangeDtos = ranges
            .Select((range, index) => new ExamDateRangeDto
            {
                RangeNumber = index + 1,
                StartDate = range.StartPersianDate,
                EndDate = range.EndPersianDate,

                IsActive =
                    string.CompareOrdinal(
                        range.StartPersianDate, today) <= 0 &&
                    string.CompareOrdinal(
                        range.EndPersianDate, today) >= 0
            })
            .ToList();

        var activeRanges = rangeDtos
            .Where(x => x.IsActive)
            .ToList();

        // فقط در صورت فعال بودن دقیقاً یک بازه، آن را معتبر می‌دانیم.
        var activeRange = activeRanges.Count == 1
            ? activeRanges[0]
            : null;

        int? activeRangeNumber = activeRange?.RangeNumber;

        string message = activeRange is not null
            ? "بازه ثبت‌نام فعال است."
            : GetInactiveMessage(rangeDtos, activeRanges, today);

        // 5. آپدیت شماره بازه فقط برای بازه اول
        //
        // اگر بازه فعال 1 باشد:
        // فقط NULL ها به 1 تبدیل می‌شوند.
        //
        // اگر بازه فعال 2 باشد:
        // هیچ آپدیتی روی ExternalExamRecords انجام نمی‌شود.
        //
        // مقادیر قبلی 1 و 2 هرگز تغییر نمی‌کنند.
        // در صورت نبود بازه فعال نیز آپدیتی انجام نمی‌شود.

        if (activeRangeNumber == 1)
        {
            await _db.ExternalExamRecords
                .Where(x =>
                    x.AgencyId == agencyId &&
                    x.PersianExecutionDate == persianExecutionDate &&
                    x.YearId == yearId &&
                    x.ExamModeId == 0 &&
                    x.OrderedRangeNumber == null &&
                    (
                        x.RegistrationPlanId == 1 ||
                        x.RegistrationPlanId == 2 ||
                        x.RegistrationPlanId == 3 ||
                        x.RegistrationPlanId == 5 ||
                        x.RegistrationPlanId == 8
                    ))
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        x => x.OrderedRangeNumber,
                        1),
                    cancellationToken);
        }

        // 6. دریافت اطلاعات بازه اول از ExternalExamRecords
        var range1Items = await _db.ExternalExamRecords
            .AsNoTracking()
            .Where(x =>
                x.AgencyId == agencyId &&
                x.PersianExecutionDate == persianExecutionDate &&
                x.YearId == yearId &&
                x.ExamModeId == 0 &&
                x.OrderedRangeNumber == 1 &&
                (
                    x.RegistrationPlanId == 1 ||
                    x.RegistrationPlanId == 2 ||
                    x.RegistrationPlanId == 3 ||
                    x.RegistrationPlanId == 5 ||
                    x.RegistrationPlanId == 8
                ))
            .GroupBy(x => new
            {
                x.EducationalLevelId,
                x.StudyFieldId,
                x.PackageId
            })
            .Select(g => new AgencyExamBookletGroupData
            {
                RangeNumber = 1,

                EducationalLevelId = g.Key.EducationalLevelId,
                StudyFieldId = g.Key.StudyFieldId,
                PackageId = g.Key.PackageId,

                Plan1Count = g.Count(x => x.RegistrationPlanId == 1),
                Plan2Count = g.Count(x => x.RegistrationPlanId == 2),
                Plan3Count = g.Count(x => x.RegistrationPlanId == 3),
                Plan5Count = g.Count(x => x.RegistrationPlanId == 5),
                Plan8Count = g.Count(x => x.RegistrationPlanId == 8)
            })
            .OrderBy(x => x.EducationalLevelId)
            .ThenBy(x => x.StudyFieldId)
            .ThenBy(x => x.PackageId)
            .ToListAsync(cancellationToken);

        // 7. دریافت اطلاعات بازه دوم از AgencyBookletItems
        //
        // بازه دوم از قبل در AgencyBookletItems ثبت شده است.
        // بنابراین هیچ نیازی به آپدیت OrderedRangeNumber
        // در ExternalExamRecords برای بازه دوم نداریم.

        var range2Items = await _db.AgencyBookletItems
            .AsNoTracking()
            .Where(item =>
                item.AgencyBooklet.AgencyId == agencyId &&
                item.AgencyBooklet.PersianExecutionDate == persianExecutionDate &&
                item.AgencyBooklet.ActiveRangeNumber == 2)
            .OrderBy(item => item.EducationalLevelId)
            .ThenBy(item => item.StudyFieldId)
            .ThenBy(item => item.PackageId)
            .Select(item => new AgencyBookletOrderedItemData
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
            })
            .ToListAsync(cancellationToken);

        // 8. دریافت سفارش‌های هر دو بازه
        // منطق قبلی OrderedItems بدون تغییر حفظ شده است.

        var orderedItems = await _db.AgencyBookletItems
            .AsNoTracking()
            .Where(item =>
                item.AgencyBooklet.AgencyId == agencyId &&
                item.AgencyBooklet.PersianExecutionDate == persianExecutionDate &&
                (
                    item.AgencyBooklet.ActiveRangeNumber == 1 ||
                    item.AgencyBooklet.ActiveRangeNumber == 2
                ))
            .OrderBy(item => item.EducationalLevelId)
            .ThenBy(item => item.StudyFieldId)
            .ThenBy(item => item.PackageId)
            .Select(item => new AgencyBookletOrderedItemData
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
            })
            .ToListAsync(cancellationToken);

        // 9. خروجی نهایی
        return new AgencyExamBookletData
        {
            AgencyId = agency.Id,
            FreeQuotaCount = agency.FreeQuotaCount,
            PersianExecutionDate = persianExecutionDate,

            IsActive = activeRange is not null,
            ActiveRangeNumber = activeRangeNumber,

            StartDate = activeRange?.StartDate,
            EndDate = activeRange?.EndDate,

            Ranges = rangeDtos,
            Message = message,

            Range1Items = range1Items,
            Range2Items = range2Items,

            OrderedItems = orderedItems
        };
    }

    private static string GetInactiveMessage(
        List<ExamDateRangeDto> ranges,
        List<ExamDateRangeDto> activeRanges,
        string today)
    {
        if (activeRanges.Count > 1)
            return "بازه‌های ثبت‌نام این تاریخ آزمون با یکدیگر هم‌پوشانی دارند.";

        if (ranges.Count == 0)
            return "برای این تاریخ آزمون بازه‌ای تعریف نشده است.";

        if (ranges.All(x =>
                string.CompareOrdinal(x.EndDate, today) < 0))
            return "بازه ثبت‌نام این تاریخ آزمون به پایان رسیده است.";

        if (ranges.All(x =>
                string.CompareOrdinal(x.StartDate, today) > 0))
            return "بازه ثبت‌نام این تاریخ آزمون هنوز شروع نشده است.";

        return "امروز خارج از بازه‌های ثبت‌نام این تاریخ آزمون است.";
    }

    private static string GetTodayPersianDate()
    {
        var timeZone = GetIranTimeZone();

        var iranDate = TimeZoneInfo.ConvertTime(
            DateTimeOffset.UtcNow,
            timeZone);

        var calendar = new PersianCalendar();
        var date = iranDate.DateTime;

        return $"{calendar.GetYear(date) % 100:D2}/" +
               $"{calendar.GetMonth(date):D2}/" +
               $"{calendar.GetDayOfMonth(date):D2}";
    }

    private static TimeZoneInfo GetIranTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(
                "Iran Standard Time");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById(
                "Asia/Tehran");
        }
    }
}


