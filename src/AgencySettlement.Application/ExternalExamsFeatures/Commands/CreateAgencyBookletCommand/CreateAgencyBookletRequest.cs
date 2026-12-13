namespace AgencySettlement.Application.ExternalExamsFeatures.Commands.CreateAgencyBookletCommand;

public class CreateAgencyBookletRequest
{
    public int AgencyId { get; set; }

    public string PersianExecutionDate { get; set; } = string.Empty;

    public int ActiveRangeNumber { get; set; }

    public List<CreateAgencyBookletItemRequest> Items { get; set; } = new();
}

public class CreateAgencyBookletItemRequest
{
    public int EducationalLevelId { get; set; }

    public int StudyFieldId { get; set; }

    public int PackageId { get; set; }

    public int WebsiteRegistrationCount { get; set; }

    public int FreeBookletCount { get; set; }

    public int HekmatBookletCount { get; set; }

    public int RialScholarshipBookletCount { get; set; }

    public int FreeScholarshipBookletCount { get; set; }

    public int TotalBookletCount { get; set; }
}