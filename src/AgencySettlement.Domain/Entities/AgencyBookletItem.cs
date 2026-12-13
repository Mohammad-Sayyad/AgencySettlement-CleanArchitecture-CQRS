namespace AgencySettlement.Domain.Entities;

public class AgencyBookletItem
{
    public long Id { get; set; }

    public long AgencyBookletId { get; set; }

    public int EducationalLevelId { get; set; }

    public int StudyFieldId { get; set; }

    public int PackageId { get; set; }

    public int WebsiteRegistrationCount { get; set; }

    public int FreeBookletCount { get; set; }

    public int HekmatBookletCount { get; set; }

    public int RialScholarshipBookletCount { get; set; }

    public int FreeScholarshipBookletCount { get; set; }

    public int TotalBookletCount { get; set; }

    public AgencyBooklet AgencyBooklet { get; set; } = null!;
}