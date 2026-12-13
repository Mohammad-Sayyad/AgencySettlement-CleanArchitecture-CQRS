using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgencySettlement.Application.DTOs.ExternalDtos
{
    public sealed class AgencyExamBookletData
    {
        public int AgencyId { get; set; }
        public int FreeQuotaCount { get; set; }

        public int Plan1Count { get; set; }
        public int Plan2Count { get; set; }
        public int Plan3Count { get; set; }
        public int Plan5Count { get; set; }
    }
}
