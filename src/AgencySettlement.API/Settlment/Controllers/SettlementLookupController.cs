using MediatR;
using Microsoft.AspNetCore.Mvc;
using static AgencySettlement.Application.Settlements.Queries.GetSettlementFiltersLookupQuery.GetSettlementLookupDtoQuery;
using AgencySettlement.Application.Settlements.Queries.GetSettlementFiltersLookupQuery;
namespace AgencySettlement.API.Settlment.Controllers
{
    [ApiController]
    [Route("api/Combo")]
    public sealed class SettlementLookupController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SettlementLookupController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("agencies")]
        public async Task<IActionResult> GetAgencies(
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetAgenciesQuery(),
                cancellationToken);

            return Ok(result);
        }

        [HttpGet("years")]
        public async Task<IActionResult> GetYears(
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetYearsQuery(),
                cancellationToken);

            return Ok(result);
        }

        [HttpGet("exam-dates")]
        public async Task<IActionResult> GetExamDates(
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetExamDatesQuery(),
                cancellationToken);

            return Ok(result);
        }


        [HttpGet("exam-dates2")]
        public async Task<IActionResult> GetExamDates2(
            CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetSecondExamDatesQuery(),
                cancellationToken);

            return Ok(result);
        }

        [HttpGet("exam-dates/{year:int}")]
        public async Task<IActionResult> GetExamDatesByYear(
    int year,
    CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetExamDatesByYearQuery(year),
                cancellationToken);

            return Ok(result);
        }

        [HttpGet("today-exam-date-ranges/{yearId:int}")]
        public async Task<IActionResult> GetTodayExamDateRanges(
    int yearId,
    CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetTodayExamDateRangesQuery(yearId),
                cancellationToken);

            return Ok(result);
        }
    }
}
