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
    public class MilestonesController : ControllerBase
    {
        private readonly IMilestoneService _milestoneService;

        public MilestonesController(IMilestoneService milestoneService)
        {
            _milestoneService = milestoneService;
        }

        // GET api/Milestones/group/{groupId}
        // Visible to the group's members, its supervisor, an admin and the department head.
        [HttpGet("group/{groupId:guid}")]
        [ProducesResponseType(typeof(List<MilestoneDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetMilestonesByGroup([FromRoute] Guid groupId)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var milestones = _milestoneService.GetMilestonesByGroup(groupId, userId);

            if (milestones == null)
            {
                return NotFound();
            }

            return Ok(milestones);
        }

        // GET api/Milestones/late
        [HttpGet("late")]
        [Authorize(Roles = "Admin,DepartmentHead")]
        [ProducesResponseType(typeof(List<MilestoneDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public IActionResult GetLateMilestones()
        {
            return Ok(_milestoneService.GetLateMilestones());
        }

        // GET api/Milestones/mine/upcoming
        [HttpGet("mine/upcoming")]
        [Authorize(Roles = "Student")]
        [ProducesResponseType(typeof(List<MilestoneDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public IActionResult GetMyUpcomingMilestones()
        {
            if (!TryGetCurrentUserId(out var studentId))
            {
                return Unauthorized();
            }

            return Ok(_milestoneService.GetMyUpcomingMilestones(studentId));
        }

        // GET api/Milestones/{id}
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(MilestoneDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetMilestoneById([FromRoute] Guid id)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var milestone = _milestoneService.GetMilestoneById(id, userId);

            if (milestone == null)
            {
                return NotFound();
            }

            return Ok(milestone);
        }

        // POST api/Milestones
        // A custom milestone added by the group's supervisor (or an admin). The standard ones are created
        // automatically when the group starts.
        [HttpPost]
        [Authorize(Roles = "Supervisor,Admin")]
        [ProducesResponseType(typeof(MilestoneDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult CreateMilestone([FromBody] CreateMilestoneDto createMilestoneDto)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            if (createMilestoneDto.GroupId == Guid.Empty)
            {
                return BadRequest("GroupId is required!");
            }

            var operation = _milestoneService.CreateMilestone(createMilestoneDto, userId);

            if (operation.Result != MilestoneActionResult.Success || operation.Milestone == null)
            {
                return ToActionResponse(operation.Result, string.Empty);
            }

            return CreatedAtAction(nameof(GetMilestoneById), new { id = operation.Milestone.Id }, operation.Milestone);
        }

        // PUT api/Milestones/{id}
        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Supervisor,Admin")]
        [ProducesResponseType(typeof(MilestoneDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult UpdateMilestone(
            [FromRoute] Guid id,
            [FromBody] UpdateMilestoneDto updateMilestoneDto)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var operation = _milestoneService.UpdateMilestone(id, updateMilestoneDto, userId);

            if (operation.Result != MilestoneActionResult.Success || operation.Milestone == null)
            {
                return ToActionResponse(operation.Result, string.Empty);
            }

            return Ok(operation.Milestone);
        }

        // DELETE api/Milestones/{id}
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Supervisor,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult DeleteMilestone([FromRoute] Guid id)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = _milestoneService.DeleteMilestone(id, userId);

            return ToActionResponse(result, "Milestone deleted successfully");
        }

        // POST api/Milestones/{id}/submit
        // A submission after the due date is recorded as Late.
        [HttpPost("{id:guid}/submit")]
        [Authorize(Roles = "Student")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult SubmitMilestone([FromRoute] Guid id)
        {
            if (!TryGetCurrentUserId(out var studentId))
            {
                return Unauthorized();
            }

            var result = _milestoneService.SubmitMilestone(id, studentId);

            return ToActionResponse(result, "Milestone submitted successfully");
        }

        // POST api/Milestones/{id}/review
        [HttpPost("{id:guid}/review")]
        [Authorize(Roles = "Supervisor,Admin")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult ReviewMilestone([FromRoute] Guid id)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var result = _milestoneService.ReviewMilestone(id, userId);

            return ToActionResponse(result, "Milestone reviewed successfully");
        }

        // Turns the service outcome into an HTTP response.
        private IActionResult ToActionResponse(MilestoneActionResult result, string successMessage)
        {
            switch (result)
            {
                case MilestoneActionResult.Success:
                    return Ok(successMessage);

                case MilestoneActionResult.NotFound:
                    return NotFound();

                case MilestoneActionResult.Forbidden:
                    return Forbid();

                case MilestoneActionResult.InvalidInput:
                    return BadRequest("The title is required and the due date must be in the future!");

                case MilestoneActionResult.NotPending:
                    return Conflict("Only a pending milestone can be changed or deleted!");

                case MilestoneActionResult.NotSubmitted:
                    return Conflict("Only a submitted or late milestone can be reviewed!");

                case MilestoneActionResult.AlreadyReviewed:
                    return Conflict("A reviewed milestone cannot be submitted again!");

                case MilestoneActionResult.GroupNotInProgress:
                    return Conflict("The group is not in progress!");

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