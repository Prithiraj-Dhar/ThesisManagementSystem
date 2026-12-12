
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Domain.Entities;

public class SupervisorRequest : BaseEntity
{
    // Parameterless constructor for EF Core
    public SupervisorRequest() : base(Guid.NewGuid())
    {
    }
    private Guid _groupId;
    private Guid _supervisorId;
    private RequestStatus _status;
    private DateTime _requestedAt;

    public Guid GroupId
    {
        get { return _groupId; }
        set { _groupId = value; }
    }

    public Guid SupervisorId
    {
        get { return _supervisorId; }
        set { _supervisorId = value; }
    }

    public RequestStatus Status
    {
        get { return _status; }
        set { _status = value; }
    }

    public DateTime RequestedAt
    {
        get { return _requestedAt; }
        set { _requestedAt = value; }
    }


    public void Accept()
    {
        if (Status != RequestStatus.Pending)
            throw new InvalidOperationException(
                "Only pending requests can be accepted.");

        Status = RequestStatus.Accepted;
    }

    public void Reject()
    {
        if (Status != RequestStatus.Pending)
            throw new InvalidOperationException(
                "Only pending requests can be rejected.");

        Status = RequestStatus.Rejected;
    }

    public void ChangeSupervisor(Guid supervisorId)
    {
        if (supervisorId == Guid.Empty)
        {
            throw new ArgumentException("A supervisor id is required.");
        }

        if (Status != RequestStatus.Pending)
        {
            throw new InvalidOperationException("Only a pending request can be changed.");
        }

        SupervisorId = supervisorId;
        RequestedAt = DateTime.UtcNow;
    }
}
