
using ThesisManagementSystem.Application.Dtos;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Application.Mappings;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Application.Services
{
    public class SupervisorRequestService : ISupervisorRequestService
    {
        private readonly ISupervisorRequestRepository _supervisorRequestRepository;
        private readonly ISupervisorRepository _supervisorRepository;
        private readonly IGroupRepository _groupRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public SupervisorRequestService(
            ISupervisorRequestRepository supervisorRequestRepository,
            ISupervisorRepository supervisorRepository,
            IGroupRepository groupRepository,
            IUserRepository userRepository,
            IUnitOfWork unitOfWork
            )
        {
            _supervisorRequestRepository = supervisorRequestRepository;
            _supervisorRepository = supervisorRepository;
            _groupRepository = groupRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
        }

        public SupervisorRequestDto? CreateSupervisorRequest(CreateSupervisorRequestDto createSupervisorRequestDto, Guid studentId)
        {
            if (createSupervisorRequestDto.GroupId == Guid.Empty ||
               createSupervisorRequestDto.SupervisorId == Guid.Empty)
            {
                return null;
            }

            // The group must exist, still be open, and have no supervisor yet.
            var group = _groupRepository.GetGroupById(createSupervisorRequestDto.GroupId);

            if (group == null || group.Status != GroupStatus.Proposed || group.SupervisorId != null)
            {
                return null;
            }

            // Only a member of the group may ask for a supervisor.
            if (!_groupRepository.IsGroupMember(group.Id, studentId))
            {
                return null;
            }

            // Early, friendly check. The final capacity check happens again when the supervisor accepts.
            var supervisor = _supervisorRepository.GetSupervisorById(createSupervisorRequestDto.SupervisorId);

            if (supervisor == null || !_supervisorRepository.HasCapacity(supervisor.Id))
            {
                return null;
            }

            // No second open request to the same supervisor for the same group.
            if (_supervisorRequestRepository.HasActiveSupervisorRequest(group.Id, supervisor.Id, null))
            {
                return null;
            }

            var supervisorRequest = new SupervisorRequest
            {
                GroupId = group.Id,
                SupervisorId = supervisor.Id,
                RequestedAt = DateTime.UtcNow
            };
            var createdSupervisorRequest = _supervisorRequestRepository.AddSupervisorRequest(supervisorRequest);

            return createdSupervisorRequest.ToDto();
        }

        public SupervisorRequestDto? DeleteSupervisorRequest(Guid id, Guid studentId)
        {
            var supervisorRequest = _supervisorRequestRepository.GetSupervisorRequestById(id);

            if (supervisorRequest == null)
            {
                return null;
            }

            if (!_groupRepository.IsGroupMember(supervisorRequest.GroupId, studentId))
            {
                return null;
            }

            // An answered request stays as history.
            if (supervisorRequest.Status != RequestStatus.Pending)
            {
                return null;
            }

            var deletedSupervisorRequest = supervisorRequest.ToDto();

            var isDeleted = _supervisorRequestRepository.DeleteSupervisorRequest(supervisorRequest);

            return isDeleted ? deletedSupervisorRequest : null;
        }

        public SupervisorRequestDto? GetSupervisorRequest(Guid id, Guid userId)
        {
            var supervisorRequest = _supervisorRequestRepository.GetSupervisorRequestById(id);

            if (supervisorRequest == null)
            {
                return null;
            }

            // Only the addressed supervisor, a member of the group, or an admin may read it.
            var isAddressedSupervisor = supervisorRequest.SupervisorId == userId;
            var isGroupMember = _groupRepository.IsGroupMember(supervisorRequest.GroupId, userId);
            var isAdmin = _userRepository.IsAdmin(userId);

            if (!isAddressedSupervisor && !isGroupMember && !isAdmin)
            {
                return null;   // looks like "not found", so ids of other people's requests are not revealed
            }

            return supervisorRequest.ToDto();
        }

        public IEnumerable<SupervisorRequestDto> GetMySupervisorRequests(Guid studentId)
        {
            return _supervisorRequestRepository.GetSupervisorRequestsByStudentId(studentId)
                    .OrderByDescending(r => r.RequestedAt)
                    .Select(r => r.ToDto())
                    .ToList();
        }

        public IEnumerable<SupervisorRequestDto> GetIncomingSupervisorRequests(Guid supervisorId)
        {
            // Pending first (it has the lowest enum value), then newest first.
            return _supervisorRequestRepository.GetSupervisorRequestsBySupervisorId(supervisorId)
                    .OrderBy(r => r.Status)
                    .ThenByDescending(r => r.RequestedAt)
                    .Select(r => r.ToDto())
                    .ToList();
        }

        public SupervisorRequestDto? UpdateSupervisorRequest(UpdateSupervisorRequestDto updateSupervisorRequestDto, Guid studentId)
        {
            var supervisorRequest = _supervisorRequestRepository.GetSupervisorRequestById(updateSupervisorRequestDto.Id);

            if (supervisorRequest == null || supervisorRequest.Status != RequestStatus.Pending)
            {
                return null;
            }

            if (!_groupRepository.IsGroupMember(supervisorRequest.GroupId, studentId))
            {
                return null;
            }

            // Asking the same supervisor again is not a change.
            if (supervisorRequest.SupervisorId == updateSupervisorRequestDto.SupervisorId)
            {
                return null;
            }

            var newSupervisor = _supervisorRepository.GetSupervisorById(updateSupervisorRequestDto.SupervisorId);

            if (newSupervisor == null || !_supervisorRepository.HasCapacity(newSupervisor.Id))
            {
                return null;
            }

            if (_supervisorRequestRepository.HasActiveSupervisorRequest(supervisorRequest.GroupId, newSupervisor.Id, supervisorRequest.Id))
            {
                return null;
            }

            supervisorRequest.ChangeSupervisor(newSupervisor.Id);

            _supervisorRequestRepository.UpdateSupervisorRequest(supervisorRequest);

            return supervisorRequest.ToDto();
        }

        public SupervisorRequestActionResult AcceptSupervisorRequest(Guid id, Guid supervisorId)
        {
            var supervisorRequest = _supervisorRequestRepository.GetSupervisorRequestById(id);

            if (supervisorRequest == null)
            {
                return SupervisorRequestActionResult.NotFound;
            }

            if (supervisorRequest.SupervisorId != supervisorId)
            {
                return SupervisorRequestActionResult.Forbidden;
            }

            if (supervisorRequest.Status != RequestStatus.Pending)
            {
                return SupervisorRequestActionResult.NotPending;
            }

            var group = _groupRepository.GetGroupById(supervisorRequest.GroupId);

            if (group == null)
            {
                return SupervisorRequestActionResult.NotFound;
            }

            if (group.Status != GroupStatus.Proposed)
            {
                return SupervisorRequestActionResult.GroupNotOpen;
            }

            if (group.SupervisorId != null)
            {
                return SupervisorRequestActionResult.GroupAlreadyHasSupervisor;
            }

            var supervisor = _supervisorRepository.GetSupervisorById(supervisorId);

            if (supervisor == null)
            {
                return SupervisorRequestActionResult.NotFound;
            }

            if (!_supervisorRepository.HasCapacity(supervisorId))
            {
                return SupervisorRequestActionResult.NoCapacity;
            }

            // All changes are made in memory first ...
            supervisorRequest.Accept();
            group.AssignSupervisor(supervisor);   // sets group.SupervisorId and supervisor.CurrentGroupCount++

            // Business choice: once a supervisor is found, the group's other open requests are closed.
            // Remove this loop if the department wants them to stay pending.
            foreach (var otherPendingRequest in _supervisorRequestRepository.GetPendingSupervisorRequestsByGroupId(group.Id))
            {
                if (otherPendingRequest.Id == supervisorRequest.Id)
                {
                    continue;
                }

                otherPendingRequest.Reject();
            }

            // ... then saved once, so it is one database transaction: everything is saved, or nothing.
            _unitOfWork.SaveChanges();

            return SupervisorRequestActionResult.Success;
        }

        public SupervisorRequestActionResult RejectSupervisorRequest(Guid id, Guid supervisorId)
        {
            var supervisorRequest = _supervisorRequestRepository.GetSupervisorRequestById(id);

            if (supervisorRequest == null)
            {
                return SupervisorRequestActionResult.NotFound;
            }

            if (supervisorRequest.SupervisorId != supervisorId)
            {
                return SupervisorRequestActionResult.Forbidden;
            }

            if (supervisorRequest.Status != RequestStatus.Pending)
            {
                return SupervisorRequestActionResult.NotPending;
            }

            supervisorRequest.Reject();

            _supervisorRequestRepository.UpdateSupervisorRequest(supervisorRequest);

            return SupervisorRequestActionResult.Success;
        }
    }
}