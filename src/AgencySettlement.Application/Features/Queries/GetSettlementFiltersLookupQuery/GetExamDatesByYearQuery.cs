using AgencySettlement.Application.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgencySettlement.Application.Features.Queries.GetSettlementFiltersLookupQuery
{
    public sealed record GetExamDatesByYearQuery(
    int Year
) : IRequest<IReadOnlyList<ExamDateLookupDto>>;
}
