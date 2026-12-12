
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Domain.Entities;

public class Student : User
{
    // Non-parameterized constructor
    public Student() : base()
    {
    }
    private string _department;
    private string _batch;
    private Guid _supervisorId;

    public string Department
    {
        get { return _department; }
        set { _department = value; }
    }

    public string Batch
    {
        get { return _batch; }
        set { _batch = value; }
    }

    public Guid SupervisorId
    {
        get { return _supervisorId; }
        set { _supervisorId = value; }
    }

   

    
    public void UpdateDepartment(string department)
    {
        if (string.IsNullOrWhiteSpace(department))
            throw new ArgumentException("Department cannot be empty.");

        Department = department;
    }

    public void UpdateBatch(string batch)
    {
        if (string.IsNullOrWhiteSpace(batch))
            throw new ArgumentException("Batch cannot be empty.");

        Batch = batch;
    }

    public void AssignSupervisor(Guid supervisorId)
    {
        if (supervisorId == Guid.Empty)
            throw new ArgumentException("SupervisorId cannot be empty.");

        SupervisorId = supervisorId;
    }
}
