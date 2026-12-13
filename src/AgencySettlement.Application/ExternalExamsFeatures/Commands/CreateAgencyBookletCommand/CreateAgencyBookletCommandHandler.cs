using AgencySettlement.Application.Abstractions.External;
using AgencySettlement.Domain.Entities;
using MediatR;
using System.Text.RegularExpressions;

namespace AgencySettlement.Application.ExternalExamsFeatures.Commands.CreateAgencyBookletCommand;

public class CreateAgencyBookletCommandHandler
    : IRequestHandler<CreateAgencyBookletCommand, CreateAgencyBookletResponse>
{
    private readonly IAgencyBookletRepository _repository;

    public CreateAgencyBookletCommandHandler(
        IAgencyBookletRepository repository)
    {
        _repository = repository;
    }

    public async Task<CreateAgencyBookletResponse> Handle(
        CreateAgencyBookletCommand command,
        CancellationToken cancellationToken)
    {
        var request = command.Request;

        ValidateRequest(request);

        var entity = new AgencyBooklet
        {
            AgencyId = request.AgencyId,
            PersianExecutionDate = request.PersianExecutionDate.Trim(),
            ActiveRangeNumber = request.ActiveRangeNumber,

            Items = request.Items.Select(item => new AgencyBookletItem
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
            }).ToList()
        };

        var result = await _repository.UpsertAsync(
            entity,
            cancellationToken);

        string operation;
        string message;

        if (result.AlreadyExists)
        {
            operation = "AlreadyExists";
            message = "این اطلاعات قبلاً با همین مقادیر ثبت شده است و تغییری اعمال نشد.";
        }
        else
        {
            operation = "Updated";
            message = "اطلاعات دفترچه‌ها با موفقیت ثبت یا به‌روزرسانی شد.";
        }
        return new CreateAgencyBookletResponse(
            Id: result.Id,
            AgencyId: request.AgencyId,
            PersianExecutionDate: entity.PersianExecutionDate,
            ActiveRangeNumber: request.ActiveRangeNumber,
            ItemsCount: result.ItemsCount,
            AlreadyExists: result.AlreadyExists,
            Updated: result.Updated,
            Operation: operation,
            Message: message
        );
    }
    //

    private static void ValidateRequest(CreateAgencyBookletRequest request)
    {
        if (request.AgencyId <= 0)
            throw new ArgumentException("شناسه نمایندگی معتبر نیست.");

        if (string.IsNullOrWhiteSpace(request.PersianExecutionDate))
            throw new ArgumentException("تاریخ اجرای آزمون الزامی است.");

        if (!Regex.IsMatch(
                request.PersianExecutionDate.Trim(),
                @"^\d{2}/\d{2}/\d{2}$"))
        {
            throw new ArgumentException(
                "فرمت تاریخ باید به صورت 05/10/04 باشد.");
        }

        if (request.ActiveRangeNumber is not (1 or 2))
            throw new ArgumentException(
                "شماره بازه فعال باید ۱ یا ۲ باشد.");

        if (request.Items == null || request.Items.Count == 0)
            throw new ArgumentException(
                "حداقل یک آیتم دفترچه باید ارسال شود.");

        var duplicateItems = request.Items
    .GroupBy(x => new
    {
        x.EducationalLevelId,
        x.StudyFieldId,
        x.PackageId
    })
    .Any(x => x.Count() > 1);

        if (duplicateItems)
        {
            throw new ArgumentException(
                "ترکیب مقطع، رشته و پکیج در آیتم‌های ارسالی نباید تکراری باشد.");
        }

        foreach (var item in request.Items)
        {
            if (item.EducationalLevelId <= 0 ||
                item.StudyFieldId <= 0 ||
                item.PackageId <= 0)
            {
                throw new ArgumentException(
                    "اطلاعات مقطع، رشته و پکیج باید معتبر باشند.");
            }

            if (item.WebsiteRegistrationCount < 0 ||
                item.FreeBookletCount < 0 ||
                item.HekmatBookletCount < 0 ||
                item.RialScholarshipBookletCount < 0 ||
                item.FreeScholarshipBookletCount < 0 ||
                item.TotalBookletCount < 0)
            {
                throw new ArgumentException(
                    "تعداد دفترچه‌ها نمی‌تواند منفی باشد.");
            }
        }
    }
}