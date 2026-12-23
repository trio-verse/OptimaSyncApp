using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Enums
{
    public enum ContentStatus : ushort
    {
        Draft,
        InReview,
        Approved,
        Rejected,
        Published
    }
}
