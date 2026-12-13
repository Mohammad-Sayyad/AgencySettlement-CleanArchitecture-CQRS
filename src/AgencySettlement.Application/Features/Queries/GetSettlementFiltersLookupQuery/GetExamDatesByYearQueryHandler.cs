//using AgencySettlement.Application.Abstractions.Persistence.ComboBoxRepository;
//using AgencySettlement.Application.DTOs;
//using MediatR;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace AgencySettlement.Application.Features.Queries.GetSettlementFiltersLookupQuery
//{
//    public sealed class GetExamDatesByYearQueryHandler
//    : IRequestHandler<GetExamDatesByYearQuery, IReadOnlyList<ExamDateLookupDto>>
//    {
//        private readonly ISettlementLookupRepository _repository;

//        public GetExamDatesByYearQueryHandler(
//            ISettlementLookupRepository repository)
//        {
//            _repository = repository;
//        }

//        public async Task<IReadOnlyList<ExamDateLookupDto>> Handle(
//            GetExamDatesByYearQuery request,
//            CancellationToken cancellationToken)
//        {
//            return await _repository.GetExamDatesByYearAsync(
//                request.Year,
//                cancellationToken);
//        }
//    }
//}
