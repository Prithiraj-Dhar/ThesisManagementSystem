using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThesisManagementSystem.Application.Dtos
{
    public class MilestoneTemplateDto
    {
        public Guid Id { get; set; }
        public string DegreeLevel { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public int DaysFromStart { get; set; }   // due date of the milestone = the day the group starts + this
    }

    // Carries both the outcome and, on success, the template (used by Create and Update).
    public class MilestoneTemplateOperationResult
    {
        public MilestoneTemplateActionResult Result { get; set; }
        public MilestoneTemplateDto? Template { get; set; }
    }

    // Outcome of the template actions, so the controller can pick the right HTTP status.
    public enum MilestoneTemplateActionResult
    {
        Success,
        NotFound,
        Duplicate,       // the degree level already has a template with this title
        InvalidInput
    }
}
