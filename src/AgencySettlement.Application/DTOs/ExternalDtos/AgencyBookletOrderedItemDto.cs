using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgencySettlement.Application.DTOs.ExternalDtos
{
    public sealed class AgencyBookletOrderedItemDto
    {
        public int EducationalLevelId { get; set; }

        public int StudyFieldId { get; set; }

        public int PackageId { get; set; }

        public int WebsiteRegistrationCount { get; set; }

        public int FreeBookletCount { get; set; }

        public int HekmatBookletCount { get; set; }

        public int RialScholarshipBookletCount { get; set; }

        public int FreeScholarshipBookletCount { get; set; }

        public int TotalBookletCount { get; set; }
    }
}
