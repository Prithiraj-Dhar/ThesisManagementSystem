using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ThesisManagementSystem.Application.Dtos;
using ThesisManagementSystem.Application.Interfaces;

namespace ThesisManagementSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjectTagsController : ControllerBase
    {
        private readonly IProjectTagService _projectTagService;

        public ProjectTagsController(IProjectTagService projectTagService)
        {
            _projectTagService = projectTagService;
        }

        // GET api/ProjectTags?search=ai
        [HttpGet]
        [ProducesResponseType(typeof(List<ProjectTagDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult GetTags([FromQuery] string? search)
        {
            return Ok(_projectTagService.GetTags(search));
        }

        // GET api/ProjectTags/{id}
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ProjectTagDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetTagById([FromRoute] Guid id)
        {
            var tag = _projectTagService.GetTagById(id);

            if (tag == null)
            {
                return NotFound();
            }

            return Ok(tag);
        }

        // POST api/ProjectTags
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ProjectTagDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult CreateTag([FromBody] CreateProjectTagDto createProjectTagDto)
        {
            var operation = _projectTagService.CreateTag(createProjectTagDto);

            if (operation.Result != ProjectTagActionResult.Success || operation.Tag == null)
            {
                return ToActionResponse(operation.Result, string.Empty);
            }

            return CreatedAtAction(nameof(GetTagById), new { id = operation.Tag.Id }, operation.Tag);
        }

        // PUT api/ProjectTags/{id}
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ProjectTagDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult UpdateTag(
            [FromRoute] Guid id,
            [FromBody] UpdateProjectTagDto updateProjectTagDto)
        {
            var operation = _projectTagService.UpdateTag(id, updateProjectTagDto);

            if (operation.Result != ProjectTagActionResult.Success || operation.Tag == null)
            {
                return ToActionResponse(operation.Result, string.Empty);
            }

            return Ok(operation.Tag);
        }

        // DELETE api/ProjectTags/{id}
        // A tag that is still used by a group cannot be deleted.
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult DeleteTag([FromRoute] Guid id)
        {
            var result = _projectTagService.DeleteTag(id);

            return ToActionResponse(result, "Project tag deleted successfully");
        }

        // GET api/ProjectTags/group/{groupId}
        // Visible to the group's members, its supervisor, an admin and the department head.
        [HttpGet("group/{groupId:guid}")]
        [ProducesResponseType(typeof(List<ProjectTagDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetGroupTags([FromRoute] Guid groupId)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var tags = _projectTagService.GetGroupTags(groupId, userId);

            if (tags == null)
            {
                return NotFound();
            }

            return Ok(tags);
        }

        // POST api/ProjectTags/group/{groupId}/{tagId}
        // A member of the group (or an admin) adds a tag while the group is still Proposed.
        [HttpPost("group/{groupId:guid}/{tagId:guid}")]
        [Authorize(Roles = "Student,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult AddTagToGroup(
            [FromRoute] Guid groupId,
            [FromRoute] Guid tagId)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = _projectTagService.AddTagToGroup(groupId, tagId, userId);

            return ToActionResponse(result, "Tag added to the group successfully");
        }

        // DELETE api/ProjectTags/group/{groupId}/{tagId}
        [HttpDelete("group/{groupId:guid}/{tagId:guid}")]
        [Authorize(Roles = "Student,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult RemoveTagFromGroup(
            [FromRoute] Guid groupId,
            [FromRoute] Guid tagId)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = _projectTagService.RemoveTagFromGroup(groupId, tagId, userId);

            return ToActionResponse(result, "Tag removed from the group successfully");
        }

        // Turns the service outcome into an HTTP response.
        private IActionResult ToActionResponse(ProjectTagActionResult result, string successMessage)
        {
            switch (result)
            {
                case ProjectTagActionResult.Success:
                    return Ok(successMessage);

                case ProjectTagActionResult.NotFound:
                    return NotFound();

                case ProjectTagActionResult.Forbidden:
                    return Forbid();

                case ProjectTagActionResult.InvalidInput:
                    return BadRequest("The tag name is required and must be 2 to 50 characters long!");

                case ProjectTagActionResult.Duplicate:
                    return Conflict("A tag with this name already exists!");

                case ProjectTagActionResult.TagInUse:
                    return Conflict("This tag is used by one or more groups, so it cannot be deleted!");

                case ProjectTagActionResult.GroupNotOpen:
                    return Conflict("The group is no longer open for changes!");

                case ProjectTagActionResult.AlreadyTagged:
                    return Conflict("This tag is already added to the group!");

                case ProjectTagActionResult.NotTagged:
                    return NotFound("This tag is not added to the group!");

                case ProjectTagActionResult.TooManyTags:
                    return Conflict("A group can have at most 5 tags!");

                default:
                    return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        // Reads the user id from the JWT. Works whether or not the "sub" claim was mapped to NameIdentifier.
        private bool TryGetCurrentUserId(out Guid userId)
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");

            return Guid.TryParse(value, out userId);
        }
    }
}