


using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Application.Interfaces
{
    public interface ISupervisorRequestRepository
    {
        SupervisorRequest? GetSupervisorRequestById(Guid id);

        // Requests sent for the groups the student belongs to.
        List<SupervisorRequest> GetSupervisorRequestsByStudentId(Guid studentId);

        // Requests addressed to this supervisor.
        List<SupervisorRequest> GetSupervisorRequestsBySupervisorId(Guid supervisorId);

        // The still-open requests of one group. Tracked, because Accept changes them.
        List<SupervisorRequest> GetPendingSupervisorRequestsByGroupId(Guid groupId);

        // True when the group already has a pending or accepted request to this supervisor.
        bool HasActiveSupervisorRequest(Guid groupId, Guid supervisorId, Guid? ignoreRequestId);

        SupervisorRequest AddSupervisorRequest(SupervisorRequest supervisorRequest);

        SupervisorRequest UpdateSupervisorRequest(SupervisorRequest supervisorRequest);

        bool DeleteSupervisorRequest(SupervisorRequest supervisorRequest);
    }
}