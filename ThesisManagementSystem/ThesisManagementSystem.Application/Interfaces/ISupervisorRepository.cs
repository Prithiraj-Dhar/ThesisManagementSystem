using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Application.Interfaces
{
    public interface ISupervisorRepository
    {
        Supervisor AddSupervisor(Supervisor supervisor);
        Supervisor UpdateSupervisor(Supervisor supervisor);
        bool DeleteSupervisor(Supervisor supervisor);
        Supervisor? GetSupervisorById(Guid id);
        List<Supervisor> GetSupervisors();
        Supervisor? GetSupervisorByEmail(string email);
        bool HasCapacity(Guid id);
        List<Student> GetMyGroups(Guid id);

    } 
}
