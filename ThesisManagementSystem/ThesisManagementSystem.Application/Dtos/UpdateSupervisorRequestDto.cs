using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThesisManagementSystem.Application.Dtos
{
    public class UpdateSupervisorRequestDto
    {
        public Guid Id { get; set; }
        public Guid SupervisorId { get; set; }   // the supervisor the student wants to ask instead
    }
}
