using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Application.Dtos
{
    public class CreateMilestoneTemplateDto
    {
        public DegreeLevel DegreeLevel { get; set; }

        [Required, StringLength(200, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        public MilestoneType Type { get; set; }

        [Range(0, 730)]
        public int DaysFromStart { get; set; }
    }
}
