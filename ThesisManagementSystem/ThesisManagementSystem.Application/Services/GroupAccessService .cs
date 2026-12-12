using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Application.Services
{
    // This version REPLACES the earlier file: it adds CanEditGroup.
    public class GroupAccessService : IGroupAccessService
    {
        private readonly IGroupRepository _groupRepository;
        private readonly IUserRepository _userRepository;

        public GroupAccessService(
            IGroupRepository groupRepository,
            IUserRepository userRepository
            )
        {
            _groupRepository = groupRepository;
            _userRepository = userRepository;
        }

        public bool CanViewGroup(Group group, Guid userId)
        {
            if (group.SupervisorId == userId)
            {
                return true;
            }

            if (_groupRepository.IsGroupMember(group.Id, userId))
            {
                return true;
            }

            var user = _userRepository.GetUserById(userId);

            return user != null && (user.Role == Role.Admin || user.Role == Role.DepartmentHead);
        }

        public bool CanManageGroup(Group group, Guid userId)
        {
            if (group.SupervisorId == userId)
            {
                return true;
            }

            var user = _userRepository.GetUserById(userId);

            return user != null && user.Role == Role.Admin;
        }

        public bool CanEditGroup(Group group, Guid userId)
        {
            if (_groupRepository.IsGroupMember(group.Id, userId))
            {
                return true;
            }

            var user = _userRepository.GetUserById(userId);

            return user != null && user.Role == Role.Admin;
        }
    }
}