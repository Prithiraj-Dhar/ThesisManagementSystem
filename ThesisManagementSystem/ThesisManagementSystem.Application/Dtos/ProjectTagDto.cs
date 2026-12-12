using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThesisManagementSystem.Application.Dtos
{
    public class ProjectTagDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }


    // Carries both the outcome and, on success, the tag (used by Create and Update).
    public class ProjectTagOperationResult
    {
        public ProjectTagActionResult Result { get; set; }
        public ProjectTagDto? Tag { get; set; }
    }

    // Outcome of the tag actions, so the controller can pick the right HTTP status.
    public enum ProjectTagActionResult
    {
        Success,
        NotFound,
        Forbidden,
        InvalidInput,
        Duplicate,        // a tag with this name already exists
        TagInUse,         // a group still uses the tag, so it cannot be deleted
        GroupNotOpen,     // the group is no longer Proposed
        AlreadyTagged,    // the group already has this tag
        NotTagged,        // the group does not have this tag
        TooManyTags       // a group can have at most 5 tags
    }
}
