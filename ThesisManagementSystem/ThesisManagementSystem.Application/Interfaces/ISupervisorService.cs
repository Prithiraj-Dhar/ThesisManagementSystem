using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Application.Dtos;

namespace ThesisManagementSystem.Application.Interfaces
{
    public interface ISupervisorService
    {
        SupervisorDto? CreateSupervisor(CreateSupervisorDto createSupervisorsDto);
        SupervisorDto GetSupervisorById(Guid id);
        SupervisorDto? UpdateSupervisor(Guid id, UpdateSupervisorDto updateSupervisorsDto);
        bool DeleteSupervisor(Guid id);
        List<SupervisorDto> GetSupervisors();
        bool? GetCapacity(Guid id);
        List<UserDto> GetMyGroups(Guid id);
        SupervisorDto SetMaxGroups(Guid id, SetMaxGroupDto setMaxGroupDto); 
    } 
}
