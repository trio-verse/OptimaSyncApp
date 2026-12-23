using OptimaSyncApp.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Models.Marketing
{
    public class ContentTransitionPolicy
    {
        public static bool CanTransition(
        ContentStatus current,
        ContentStatus next,
        bool isAdmin)
        {
            return current switch
            {
                ContentStatus.Draft =>
                    next == ContentStatus.InReview ||
                    (isAdmin &&
                        (next == ContentStatus.Approved ||
                         next == ContentStatus.Published)),

                ContentStatus.InReview =>
                    next == ContentStatus.Draft ||
                    (isAdmin &&
                        (next == ContentStatus.Approved ||
                         next == ContentStatus.Rejected ||
                         next == ContentStatus.Published)),

                ContentStatus.Rejected =>
                    next == ContentStatus.Draft ||
                    (isAdmin &&
                        (next == ContentStatus.InReview ||
                         next == ContentStatus.Approved ||
                         next == ContentStatus.Published)),

                ContentStatus.Approved =>
                    next == ContentStatus.Published ||
                    (isAdmin &&
                        (next == ContentStatus.Rejected ||
                         next == ContentStatus.Draft)),

                ContentStatus.Published =>
                    next == ContentStatus.Draft,

                _ => false
            };
        }
    }
}
