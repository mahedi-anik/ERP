using Base.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MasterData.Domain.Entities
{
    public class Section : AuditTrailBase
    {
        public int ClassId { get; set; }
        public string? SectionName { get; set; }
    }
}
