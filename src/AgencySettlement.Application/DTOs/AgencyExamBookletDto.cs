
using AgencySettlement.Application.DTOs.ExternalDtos;

namespace AgencySettlement.Application.DTOs;

public sealed class AgencyExamBookletDto
{
    public int AgencyId { get; set; }

    public int TotalBookletCount { get; set; }

    public bool IsActive { get; set; }

    public string PersianExecutionDate { get; set; } = null!;

    public string? StartDate { get; set; }

    public string? EndDate { get; set; }

    public string? Message { get; set; }

    public int? ActiveRangeNumber { get; set; }

    public List<ExamDateRangeDto> Ranges { get; set; } = new();

    // ثبت‌نامی‌های بازه اول
    public List<AgencyExamBookletGroupDto> Range1Items { get; set; } = new();

    // ثبت‌نامی‌های بازه دوم
    public List<AgencyExamBookletGroupDto> Range2Items { get; set; } = new();

    // سفارش‌های ثبت‌شده در جداول جدید
    public List<AgencyBookletOrderedItemDto> OrderedItems { get; set; } = new();
}

public sealed class AgencyExamBookletGroupDto
{
    public int EducationalLevelId { get; set; }

    public int StudyFieldId { get; set; }

    public int PackageId { get; set; }

    public int WebsiteRegistrationCount { get; set; }

    // ثبت‌نام آزاد - پلن 1
    public int FreeBookletCount { get; set; }

    // ثبت‌نام حکمت - پلن 2
    public int HekmatBookletCount { get; set; }

    // بورسیه ریالی - پلن 3 و باقی‌مانده پلن 5
    public int RialScholarshipBookletCount { get; set; }

    // بورسیه رایگان - پلن 5
    public int FreeScholarshipBookletCount { get; set; }

    public int TotalBookletCount { get; set; }
}

public class AgencyBookletOrderedItemData
{
    public int EducationalLevelId { get; set; }

    public int StudyFieldId { get; set; }

    public int PackageId { get; set; }

    public int FreeBookletCount { get; set; }

    public int HekmatBookletCount { get; set; }
    public int WebsiteRegistrationCount { get; set; }
    public int RialScholarshipBookletCount { get; set; }

    public int FreeScholarshipBookletCount { get; set; }

    public int TotalBookletCount { get; set; }
}

public sealed class AgencyExamBookletData
{
    public int AgencyId { get; set; }

    public int FreeQuotaCount { get; set; }

    public int? ActiveRangeNumber { get; set; }

    public bool IsActive { get; set; }

    public string PersianExecutionDate { get; set; } = null!;

    public string? StartDate { get; set; }

    public string? EndDate { get; set; }

    public string? Message { get; set; }

    public List<ExamDateRangeDto> Ranges { get; set; } = new();

    // ثبت‌نامی‌های خام بازه اول
    public List<AgencyExamBookletGroupData> Range1Items { get; set; } = new();

    // ثبت‌نامی‌های خام بازه دوم
    public List<AgencyBookletOrderedItemData> Range2Items { get; set; } = new();

    // سفارش‌های ذخیره‌شده
    public List<AgencyBookletOrderedItemData> OrderedItems { get; set; } = new();
}

public sealed class AgencyExamBookletGroupData
{
    public int EducationalLevelId { get; set; }

    public int StudyFieldId { get; set; }

    public int PackageId { get; set; }

    public int RangeNumber { get; set; }

    public int Plan1Count { get; set; }

    public int Plan2Count { get; set; }

    public int Plan3Count { get; set; }

    public int Plan5Count { get; set; }

    public int Plan8Count { get; set; }
}
