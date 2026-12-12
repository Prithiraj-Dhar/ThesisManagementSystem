using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ThesisManagementSystem.Application.Dtos;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GroupsController : ControllerBase
    {
        private readonly IGroupService _groupService;

        public GroupsController(IGroupService groupService)
        {
            _groupService = groupService;
        }

        // GET api/Groups?status=Proposed&degreeLevel=BSc
        [HttpGet]
        [Authorize(Roles = "Admin,DepartmentHead")]
        [ProducesResponseType(typeof(List<GroupDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public IActionResult GetGroups(
            [FromQuery] GroupStatus? status,
            [FromQuery] DegreeLevel? degreeLevel)
        {
            return Ok(_groupService.GetGroups(status, degreeLevel));
        }

        // GET api/Groups/mine
        [HttpGet("mine")]
        [Authorize(Roles = "Student")]
        [ProducesResponseType(typeof(List<GroupDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public IActionResult GetMyGroups()
        {
            if (!TryGetCurrentUserId(out var studentId))
            {
                return Unauthorized();
            }

            return Ok(_groupService.GetMyGroups(studentId));
        }

        // GET api/Groups/{id}
        // Visible to the group's members, its supervisor, an admin and the department head.
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(GroupDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetGroupById([FromRoute] Guid id)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var group = _groupService.GetGroupById(id, userId);

            if (group == null)
            {
                return NotFound();
            }

            return Ok(group);
        }

        // POST api/Groups
        [HttpPost]
        [Authorize(Roles = "Student")]
        [ProducesResponseType(typeof(GroupDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult CreateGroup([FromBody] CreateGroupDto createGroupDto)
        {
            if (!TryGetCurrentUserId(out var studentId))
            {
                return Unauthorized();
            }

            var createdGroup = _groupService.CreateGroup(createGroupDto, studentId);

            if (createdGroup == null)
            {
                return Conflict("The group could not be created. You may already belong to an active group!");
            }

            return CreatedAtAction(nameof(GetGroupById), new { id = createdGroup.Id }, createdGroup);
        }

        // PUT api/Groups/{id}
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Student")]
        [ProducesResponseType(typeof(GroupDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult UpdateGroup(
            [FromRoute] Guid id,
            [FromBody] UpdateGroupDto updateGroupDto)
        {
            if (!TryGetCurrentUserId(out var studentId))
            {
                return Unauthorized();
            }

            var updatedGroup = _groupService.UpdateGroup(id, updateGroupDto, studentId);

            if (updatedGroup == null)
            {
                return Conflict("The group could not be updated. It may not exist, you may not be a member of it, or it is no longer open for changes!");
            }

            return Ok(updatedGroup);
        }

        // GET api/Groups/{id}/members
        [HttpGet("{id:guid}/members")]
        [ProducesResponseType(typeof(List<GroupMemberDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetMembers([FromRoute] Guid id)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var members = _groupService.GetMembers(id, userId);

            if (members == null)
            {
                return NotFound();
            }

            return Ok(members);
        }

        // POST api/Groups/{id}/members
        [HttpPost("{id:guid}/members")]
        [Authorize(Roles = "Student")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult AddMember(
            [FromRoute] Guid id,
            [FromBody] AddGroupMemberDto addGroupMemberDto)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            if (addGroupMemberDto.StudentId == Guid.Empty)
            {
                return BadRequest("StudentId is required!");
            }

            var result = _groupService.AddMember(id, addGroupMemberDto, userId);

            return ToActionResponse(result, "Member added successfully");
        }

        // DELETE api/Groups/{id}/members/{studentId}
        // A member can remove themself or another member. An admin can remove anyone.
        [HttpDelete("{id:guid}/members/{studentId:guid}")]
        [Authorize(Roles = "Student,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult RemoveMember(
            [FromRoute] Guid id,
            [FromRoute] Guid studentId)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = _groupService.RemoveMember(id, studentId, userId);

            return ToActionResponse(result, "Member removed successfully");
        }

        // POST api/Groups/{id}/assign-supervisor
        [HttpPost("{id:guid}/assign-supervisor")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult AssignSupervisor(
            [FromRoute] Guid id,
            [FromBody] AssignGroupSupervisorDto assignGroupSupervisorDto)
        {
            if (assignGroupSupervisorDto.SupervisorId == Guid.Empty)
            {
                return BadRequest("SupervisorId is required!");
            }

            var result = _groupService.AssignSupervisor(id, assignGroupSupervisorDto);

            return ToActionResponse(result, "Supervisor assigned successfully");
        }

        // POST api/Groups/{id}/approve
        [HttpPost("{id:guid}/approve")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult ApproveGroup([FromRoute] Guid id)
        {
            var result = _groupService.ApproveGroup(id);

            return ToActionResponse(result, "Group approved successfully");
        }

        // POST api/Groups/{id}/reject
        [HttpPost("{id:guid}/reject")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult RejectGroup([FromRoute] Guid id)
        {
            var result = _groupService.RejectGroup(id);

            return ToActionResponse(result, "Group rejected!");
        }

        // POST api/Groups/{id}/start
        [HttpPost("{id:guid}/start")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult StartGroup([FromRoute] Guid id)
        {
            var result = _groupService.StartGroup(id);

            return ToActionResponse(result, "Group started successfully");
        }

        // Turns the service outcome into an HTTP response.
        private IActionResult ToActionResponse(GroupActionResult result, string successMessage)
        {
            switch (result)
            {
                case GroupActionResult.Success:
                    return Ok(successMessage);

                case GroupActionResult.NotFound:
                    return NotFound();

                case GroupActionResult.Forbidden:
                    return Forbid();

                case GroupActionResult.GroupNotOpen:
                    return Conflict("The group is no longer open for changes!");

                case GroupActionResult.GroupFull:
                    return Conflict("A group cannot have more than 4 members!");

                case GroupActionResult.AlreadyMember:
                    return Conflict("This student is already a member of the group!");

                case GroupActionResult.NotAMember:
                    return NotFound("This student is not a member of the group!");

                case GroupActionResult.StudentNotFound:
                    return NotFound("Student not found!");

                case GroupActionResult.StudentInAnotherGroup:
                    return Conflict("This student already belongs to another active group!");

                case GroupActionResult.SupervisorNotFound:
                    return NotFound("Supervisor not found!");

                case GroupActionResult.NoCapacity:
                    return Conflict("The supervisor has no capacity left!");

                case GroupActionResult.GroupAlreadyHasSupervisor:
                    return Conflict("The group already has a supervisor!");

                case GroupActionResult.NotEnoughMembers:
                    return Conflict("A group needs at least 2 members to be approved!");

                case GroupActionResult.NoSupervisor:
                    return Conflict("A group needs an assigned supervisor to be approved!");

                case GroupActionResult.NotApproved:
                    return Conflict("Only an approved group can be started!");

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