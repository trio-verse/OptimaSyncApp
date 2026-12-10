using OptimaSyncApp.Core.Models.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OptimaSyncApp.Core.Models
{
    public class OrganizationMember
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid OrganizationId { get; set; }
        public Organization Organization { get; set; } = default!;
        public string UserId { get; set; } = default!;
        public OptimaUser User { get; set; } = default!;
        public string Role { get; set; } = "Member";
        public bool IsActive { get; set; } = true;
        public DateTime JoinedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
