using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Enums
{
    public enum MarketingPlanStatus : ushort
    {
        Active,
        Draft,
        Paused,
        Completed,
        Cancelled
    }
}
