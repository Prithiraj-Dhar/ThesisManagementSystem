using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Application.Dtos
{
    public class CreateSupervisorDto
    {
        [Required]
        [StringLength(50)]
        public required string Name { get; set; }


        [Required]
        [EmailAddress]
        public required string Email { get; set; }
        public required Role Role { get; set; }
        public required int MaxGroups { get; set; }
        public required string Password { get; set; }
    }
}
