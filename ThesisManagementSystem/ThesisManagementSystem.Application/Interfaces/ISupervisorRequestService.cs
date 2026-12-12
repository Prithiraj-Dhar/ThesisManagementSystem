

using ThesisManagementSystem.Application.Dtos;

namespace ThesisManagementSystem.Application.Interfaces
{
    public interface ISupervisorRequestService
    {
        // Returns null when the request does not exist or the user is not involved in it.
        SupervisorRequestDto? GetSupervisorRequest(Guid id, Guid userId);

        // Requests sent for the groups the student belongs to.
        IEnumerable<SupervisorRequestDto> GetMySupervisorRequests(Guid studentId);

        // Requests addressed to this supervisor.
        IEnumerable<SupervisorRequestDto> GetIncomingSupervisorRequests(Guid supervisorId);

        // Returns null when a rule fails: not a group member, group not open, or the request already exists.
        SupervisorRequestDto? CreateSupervisorRequest(CreateSupervisorRequestDto createSupervisorRequestDto, Guid studentId);

        // Only a pending request of the student's own group can be changed. Returns null otherwise.
        SupervisorRequestDto? UpdateSupervisorRequest(UpdateSupervisorRequestDto updateSupervisorRequestDto, Guid studentId);

        // Returns the deleted request, or null when it was not found or is not the student's.
        SupervisorRequestDto? DeleteSupervisorRequest(Guid id, Guid studentId);

        SupervisorRequestActionResult AcceptSupervisorRequest(Guid id, Guid supervisorId);

        SupervisorRequestActionResult RejectSupervisorRequest(Guid id, Guid supervisorId);
    }
}
