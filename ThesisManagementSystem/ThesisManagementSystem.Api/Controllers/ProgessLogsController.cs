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
    public class ProgressLogsController : ControllerBase
    {
        private readonly IProgressLogService _progressLogService;

        public ProgressLogsController(IProgressLogService progressLogService)
        {
            _progressLogService = progressLogService;
        }

        // GET api/ProgressLogs/milestone/{milestoneId}
        // The full version history of a milestone, newest version first.
        // Visible to the group's members, its supervisor, an admin and the department head.
        [HttpGet("milestone/{milestoneId:guid}")]
        [ProducesResponseType(typeof(List<ProgressLogDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetProgressLogsByMilestone([FromRoute] Guid milestoneId)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var progressLogs = _progressLogService.GetProgressLogsByMilestone(milestoneId, userId);

            if (progressLogs == null)
            {
                return NotFound();
            }

            return Ok(progressLogs);
        }

        // GET api/ProgressLogs/pending-review
        // The supervisor's inbox: logs of their groups that still wait for a review, oldest first.
        [HttpGet("pending-review")]
        [Authorize(Roles = "Supervisor")]
        [ProducesResponseType(typeof(List<ProgressLogDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public IActionResult GetPendingReviews()
        {
            if (!TryGetCurrentUserId(out var supervisorId))
            {
                return Unauthorized();
            }

            return Ok(_progressLogService.GetPendingReviews(supervisorId));
        }

        // GET api/ProgressLogs/{id}
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ProgressLogDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetProgressLogById([FromRoute] Guid id)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var progressLog = _progressLogService.GetProgressLogById(id, userId);

            if (progressLog == null)
            {
                return NotFound();
            }

            return Ok(progressLog);
        }

        // POST api/ProgressLogs
        // Every submission becomes a new version of the milestone's history. Logs are never edited or deleted.
        [HttpPost]
        [Authorize(Roles = "Student")]
        [ProducesResponseType(typeof(ProgressLogDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult SubmitProgressLog([FromBody] SubmitProgressLogDto submitProgressLogDto)
        {
            if (!TryGetCurrentUserId(out var studentId))
            {
                return Unauthorized();
            }

            if (submitProgressLogDto.MilestoneId == Guid.Empty)
            {
                return BadRequest("MilestoneId is required!");
            }

            var operation = _progressLogService.SubmitProgressLog(submitProgressLogDto, studentId);

            if (operation.Result != ProgressLogActionResult.Success || operation.ProgressLog == null)
            {
                return ToActionResponse(operation.Result, string.Empty);
            }

            return CreatedAtAction(nameof(GetProgressLogById), new { id = operation.ProgressLog.Id }, operation.ProgressLog);
        }

        // POST api/ProgressLogs/{id}/review
        // The group's supervisor (or an admin) adds a comment and marks the log Reviewed or NeedsRevision.
        [HttpPost("{id:guid}/review")]
        [Authorize(Roles = "Supervisor,Admin")]
        [ProducesResponseType(typeof(ProgressLogDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult ReviewProgressLog(
            [FromRoute] Guid id,
            [FromBody] ReviewProgressLogDto reviewProgressLogDto)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var operation = _progressLogService.ReviewProgressLog(id, reviewProgressLogDto, userId);

            if (operation.Result != ProgressLogActionResult.Success || operation.ProgressLog == null)
            {
                return ToActionResponse(operation.Result, string.Empty);
            }

            return Ok(operation.ProgressLog);
        }

        // Turns the service outcome into an HTTP response.
        private IActionResult ToActionResponse(ProgressLogActionResult result, string successMessage)
        {
            switch (result)
            {
                case ProgressLogActionResult.Success:
                    return Ok(successMessage);

                case ProgressLogActionResult.NotFound:
                    return NotFound();

                case ProgressLogActionResult.Forbidden:
                    return Forbid();

                case ProgressLogActionResult.InvalidInput:
                    return BadRequest("The content is required and the attachment link must be a valid http or https address!");

                case ProgressLogActionResult.GroupNotInProgress:
                    return Conflict("The group is not in progress!");

                case ProgressLogActionResult.MilestoneClosed:
                    return Conflict("This milestone is already reviewed, so no more logs can be added!");

                case ProgressLogActionResult.AlreadyReviewed:
                    return Conflict("This log has already been reviewed. The student should submit a new version!");

                case ProgressLogActionResult.ConcurrentSubmission:
                    return Conflict("Another version was submitted at the same time. Please try again!");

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