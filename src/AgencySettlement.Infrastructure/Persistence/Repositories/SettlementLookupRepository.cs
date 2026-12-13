using AgencySettlement.Application.Abstractions.Persistence.ComboBoxRepository;
using AgencySettlement.Application.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgencySettlement.Infrastructure.Persistence.Repositories
{
    public sealed class SettlementLookupRepository
    : ISettlementLookupRepository
    {
        private readonly AgencySettlementDbContext _context;

        public SettlementLookupRepository(
            AgencySettlementDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<AgencyLookupDto>> GetAgenciesAsync(
            CancellationToken cancellationToken)
        {
            return await _context.Agencies
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .Select(x => new AgencyLookupDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    DetailCode = x.DetailCode,
                    StateId = x.StateId,
                    RegionId = x.RegionId
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<YearLookupDto>> GetYearsAsync(
            CancellationToken cancellationToken)
        {
            return await _context.YearTypes
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new YearLookupDto
                {
                    Id = x.Id,
                    Name = x.Name
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<ExamDateLookupDto>> GetExamDatesAsync(
            CancellationToken cancellationToken)
        {
            return await _context.ExamDates
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new ExamDateLookupDto
                {
                    Id = x.Id,
                    PersianDate = x.PersianDate
                })
                .ToListAsync(cancellationToken);
        }
        public async Task<IReadOnlyList<SecondExamDateLookupDto>> GetSecondExamDatesAsync(
            CancellationToken cancellationToken)
        {
            return await _context.ExamDates
                .AsNoTracking()
                .OrderByDescending(x => x.Id)
                .Select(x => new SecondExamDateLookupDto
                {
                    Id = x.Id,
                    SecondPersianDate = x.PersianDate
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<string>> GetExamDatesByYearAsync(
       int yearId,
       CancellationToken cancellationToken)
        {
            return await _context.ExamDates
                .AsNoTracking()
                .Where(x => x.YearId == yearId)
                .OrderBy(x => x.PersianDate)
                .Select(x => x.PersianDate)
                .ToListAsync(cancellationToken);
        }


        public async Task<IReadOnlyList<TodayExamDateRangeDto>> GetTodayExamDateRangesAsync(
    int yearId,
    string todayPersianDate,
    CancellationToken cancellationToken)
        {
            return await (
                from examDate in _context.ExamDates.AsNoTracking()
                join range in _context.ExamDateRanges.AsNoTracking()
                    on examDate.Id equals range.ExamDateId
                where examDate.YearId == yearId
                      && range.StartPersianDate.CompareTo(todayPersianDate) <= 0
                      && range.EndPersianDate.CompareTo(todayPersianDate) >= 0
                orderby examDate.PersianDate
                select new TodayExamDateRangeDto
                {
                    ExamDate = examDate.PersianDate,
                    StartDate = range.StartPersianDate,
                    EndDate = range.EndPersianDate
                }
            ).ToListAsync(cancellationToken);
        }
        //    public async Task<IReadOnlyList<ExamDateLookupDto>> GetExamDatesAsync(
        //string fromDate,
        //string toDate,
        //CancellationToken cancellationToken)
        //    {
        //        return await _context.ExamDates
        //            .AsNoTracking()
        //            .Where(x => string.Compare(x.PersianDate, fromDate) >= 0 &&
        //                        string.Compare(x.PersianDate, toDate) <= 0)
        //            .OrderBy(x => x.Id)
        //            .Select(x => new ExamDateLookupDto
        //            {
        //                Id = x.Id,
        //                PersianDate = x.PersianDate
        //            })
        //            .ToListAsync(cancellationToken);
        //    }
    }
}
