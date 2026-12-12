
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Domain.Enums;
using ThesisManagementSystem.Infrastructure.Persistence;   // adjust to the namespace of your AppDbContext

namespace ThesisManagementSystem.Infrastructure.Repositories
{
    public class SupervisorRequestRepository : ISupervisorRequestRepository
    {
        private readonly ThesisMangementDbContext _context;

        public SupervisorRequestRepository(ThesisMangementDbContext context)
        {
            _context = context;
        }

        public SupervisorRequest AddSupervisorRequest(SupervisorRequest supervisorRequest)
        {
            _context.SupervisorRequests.Add(supervisorRequest);
            _context.SaveChanges();

            return supervisorRequest;
        }

        public bool DeleteSupervisorRequest(SupervisorRequest supervisorRequest)
        {
            _context.SupervisorRequests.Remove(supervisorRequest);

            return _context.SaveChanges() > 0;
        }

        public SupervisorRequest? GetSupervisorRequestById(Guid id)
        {
            return _context.SupervisorRequests.FirstOrDefault(r => r.Id == id);
        }

        public List<SupervisorRequest> GetPendingSupervisorRequestsByGroupId(Guid groupId)
        {
            return _context.SupervisorRequests
                .Where(r => r.GroupId == groupId && r.Status == RequestStatus.Pending)
                .ToList();
        }

        public List<SupervisorRequest> GetSupervisorRequestsByStudentId(Guid studentId)
        {
            var myGroupIds = _context.GroupMemberships
                .Where(m => m.StudentId == studentId)
                .Select(m => m.GroupId);

            return _context.SupervisorRequests
                .Where(r => myGroupIds.Contains(r.GroupId))
                .ToList();
        }

        public List<SupervisorRequest> GetSupervisorRequestsBySupervisorId(Guid supervisorId)
        {
            return _context.SupervisorRequests
                .Where(r => r.SupervisorId == supervisorId)
                .ToList();
        }

        public bool HasActiveSupervisorRequest(Guid groupId, Guid supervisorId, Guid? ignoreRequestId)
        {
            // A rejected request does not count, so a student may ask the same supervisor again later.
            return _context.SupervisorRequests.Any(r => r.GroupId == groupId
                                                        && r.SupervisorId == supervisorId
                                                        && r.Status != RequestStatus.Rejected
                                                        && (ignoreRequestId == null || r.Id != ignoreRequestId));
        }

        public SupervisorRequest UpdateSupervisorRequest(SupervisorRequest supervisorRequest)
        {
            _context.SaveChanges();

            return supervisorRequest;
        }
    }
}