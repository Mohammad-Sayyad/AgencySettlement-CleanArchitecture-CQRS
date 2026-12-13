using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgencySettlement.Domain.Entities
{
    public sealed class ExamDateRange
    {
        public int Id { get; set; }

        public int ExamDateId { get; set; }

        public string StartPersianDate { get; set; } = null!;

        public string EndPersianDate { get; set; } = null!;
    }
}
