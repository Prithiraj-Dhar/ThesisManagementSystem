using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Application.Interfaces
{
    // The access rules around a group, in one place. GroupService and MilestoneService have their own
    // private copies of CanViewGroup / CanManageGroup; they can switch to this service later.
    // This version REPLACES the earlier file: it adds CanEditGroup.
    public interface IGroupAccessService
    {
        // The group's members, its supervisor, an admin and the department head.
        bool CanViewGroup(Group group, Guid userId);

        // The group's own supervisor or an admin.
        bool CanManageGroup(Group group, Guid userId);

        // The group's members or an admin.
        bool CanEditGroup(Group group, Guid userId);
    }
}