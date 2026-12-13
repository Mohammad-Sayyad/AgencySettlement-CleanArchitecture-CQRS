namespace AgencySettlement.Application.ExternalExamsFeatures.Commands.CreateAgencyBookletCommand
{
    public record CreateAgencyBookletResponse
   (
       long Id,
       int AgencyId,
       string PersianExecutionDate,
       int ActiveRangeNumber,
       int ItemsCount,
       bool AlreadyExists,
       bool Updated,
       string Operation,
       string Message
   );
}