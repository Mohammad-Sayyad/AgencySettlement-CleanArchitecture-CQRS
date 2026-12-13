
using AgencySettlement.Application.DTOs;
using MediatR;

namespace AgencySettlement.Application.ExternalExamsFeatures.Queris.GetAgencyExamBookletsQuerys;

public sealed record GetAgencyExamBookletsQuery(
    string PersianExecutionDate,
    int AgencyId,
    int YearId
) : IRequest<AgencyExamBookletDto?>;
