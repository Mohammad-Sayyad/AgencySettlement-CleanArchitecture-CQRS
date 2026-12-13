
using AgencySettlement.Application.Abstractions.Persistence.ComboBoxRepository;
using AgencySettlement.Application.DTOs;
using MediatR;
using System.Globalization;
using static AgencySettlement.Application.Settlements.Queries.GetSettlementFiltersLookupQuery.GetSettlementLookupDtoQuery;

namespace AgencySettlement.Application.Settlements.Queries.GetSettlementFiltersLookupQuery
{
    public sealed class GetAgenciesQueryHandler
        : IRequestHandler<GetAgenciesQuery, IReadOnlyList<AgencyLookupDto>>
    {
        private readonly ISettlementLookupRepository _repository;

        public GetAgenciesQueryHandler(ISettlementLookupRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<AgencyLookupDto>> Handle(
            GetAgenciesQuery request,
            CancellationToken cancellationToken)
        {
            return await _repository.GetAgenciesAsync(cancellationToken);
        }
    }

    public sealed class GetYearsQueryHandler
        : IRequestHandler<GetYearsQuery, IReadOnlyList<YearLookupDto>>
    {
        private readonly ISettlementLookupRepository _repository;

        public GetYearsQueryHandler(ISettlementLookupRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<YearLookupDto>> Handle(
            GetYearsQuery request,
            CancellationToken cancellationToken)
        {
            return await _repository.GetYearsAsync(cancellationToken);
        }
    }

    public sealed class GetExamDatesQueryHandler
        : IRequestHandler<GetExamDatesQuery, IReadOnlyList<ExamDateLookupDto>>
    {
        private readonly ISettlementLookupRepository _repository;

        public GetExamDatesQueryHandler(ISettlementLookupRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<ExamDateLookupDto>> Handle(
            GetExamDatesQuery request,
            CancellationToken cancellationToken)
        {
            return await _repository.GetExamDatesAsync(cancellationToken);
        }
    }

    public sealed class GetSecondExamDatesQueryHandler
        : IRequestHandler<GetSecondExamDatesQuery, IReadOnlyList<SecondExamDateLookupDto>>
    {
        private readonly ISettlementLookupRepository _repository;

        public GetSecondExamDatesQueryHandler(ISettlementLookupRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<SecondExamDateLookupDto>> Handle(
            GetSecondExamDatesQuery request,
            CancellationToken cancellationToken)
        {
            return await _repository.GetSecondExamDatesAsync(cancellationToken);
        }
    }

    public sealed class GetExamDatesByYearQueryHandler
        : IRequestHandler<GetExamDatesByYearQuery, IReadOnlyList<string>>
    {
        private readonly ISettlementLookupRepository _repository;

        public GetExamDatesByYearQueryHandler(ISettlementLookupRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<string>> Handle(
            GetExamDatesByYearQuery request,
            CancellationToken cancellationToken)
        {
            return await _repository.GetExamDatesByYearAsync(
                request.YearId,
                cancellationToken);
        }
    }

    public sealed class GetTodayExamDateRangesQueryHandler
        : IRequestHandler<GetTodayExamDateRangesQuery, IReadOnlyList<TodayExamDateRangeDto>>
    {
        private readonly ISettlementLookupRepository _repository;

        public GetTodayExamDateRangesQueryHandler(ISettlementLookupRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<TodayExamDateRangeDto>> Handle(
            GetTodayExamDateRangesQuery request,
            CancellationToken cancellationToken)
        {
            var todayPersianDate = GetTodayPersianDate();

            return await _repository.GetTodayExamDateRangesAsync(
                request.YearId,
                todayPersianDate,
                cancellationToken);
        }

        private static string GetTodayPersianDate()
        {
            var iranTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Iran Standard Time");
            var iranDate = TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, iranTimeZone);

            var calendar = new PersianCalendar();
            var date = iranDate.DateTime;

            return $"{calendar.GetYear(date) % 100:D2}/" +
                   $"{calendar.GetMonth(date):D2}/" +
                   $"{calendar.GetDayOfMonth(date):D2}";
        }
    }
}
