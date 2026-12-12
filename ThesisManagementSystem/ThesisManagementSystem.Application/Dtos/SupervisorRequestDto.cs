using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThesisManagementSystem.Application.Dtos
{
    public class SupervisorRequestDto
    {
        public Guid Id { get; set; }
        public Guid GroupId { get; set; }
        public Guid SupervisorId { get; set; }
        public string Status { get; set; } = string.Empty;   // Pending, Accepted or Rejected
        public DateTime RequestedAt { get; set; }
    }

    // Outcome of Accept / Reject, so the controller can pick the right HTTP status.
    public enum SupervisorRequestActionResult
    {
        Success,
        NotFound,
        Forbidden,
        NotPending,
        GroupNotOpen,
        GroupAlreadyHasSupervisor,
        NoCapacity
    }
}
