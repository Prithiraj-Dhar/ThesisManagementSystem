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
    public class SupervisorRequestController : ControllerBase
    {
        private readonly ISupervisorRequestService _supervisorRequestService;

        public SupervisorRequestController(ISupervisorRequestService supervisorRequestService)
        {
            _supervisorRequestService = supervisorRequestService;
        }

        // GET api/SupervisorRequest/{id}
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(SupervisorRequestDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetSupervisorRequest([FromRoute] Guid id)
        {
            if (!TryGetCurrentUserId(out var userId))
            {
                return Unauthorized();
            }

            var supervisorRequest = _supervisorRequestService.GetSupervisorRequest(id, userId);

            if (supervisorRequest == null)
            {
                return NotFound();
            }

            return Ok(supervisorRequest);
        }

        // GET api/SupervisorRequest/mine
        [HttpGet("mine")]
        [Authorize(Roles = "Student")]
        [ProducesResponseType(typeof(IEnumerable<SupervisorRequestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public IActionResult GetMySupervisorRequests()
        {
            if (!TryGetCurrentUserId(out var studentId))
            {
                return Unauthorized();
            }

            var mySupervisorRequests = _supervisorRequestService.GetMySupervisorRequests(studentId);

            return Ok(mySupervisorRequests);
        }

        // GET api/SupervisorRequest/incoming
        [HttpGet("incoming")]
        [Authorize(Roles = "Supervisor")]
        [ProducesResponseType(typeof(IEnumerable<SupervisorRequestDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public IActionResult GetIncomingSupervisorRequests()
        {
            if (!TryGetCurrentUserId(out var supervisorId))
            {
                return Unauthorized();
            }

            var incomingSupervisorRequests = _supervisorRequestService.GetIncomingSupervisorRequests(supervisorId);

            return Ok(incomingSupervisorRequests);
        }

        // POST api/SupervisorRequest
        [HttpPost]
        [Authorize(Roles = "Student")]
        [ProducesResponseType(typeof(SupervisorRequestDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult CreateSupervisorRequest([FromBody] CreateSupervisorRequestDto createSupervisorRequestDto)
        {
            if (!TryGetCurrentUserId(out var studentId))
            {
                return Unauthorized();
            }

            if (createSupervisorRequestDto.GroupId == Guid.Empty ||
                createSupervisorRequestDto.SupervisorId == Guid.Empty)
            {
                return BadRequest("GroupId and SupervisorId are required!");
            }

            var createdSupervisorRequest = _supervisorRequestService.CreateSupervisorRequest(createSupervisorRequestDto, studentId);

            if (createdSupervisorRequest == null)
            {
                return Conflict("The supervisor request could not be created. The group may not be open, you may not be a member of it, or the same request already exists!");
            }

            return CreatedAtAction(nameof(GetSupervisorRequest), new { id = createdSupervisorRequest.Id }, createdSupervisorRequest);
        }

        // PUT api/SupervisorRequest
        [HttpPut]
        [Authorize(Roles = "Student")]
        [ProducesResponseType(typeof(SupervisorRequestDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult UpdateSupervisorRequest([FromBody] UpdateSupervisorRequestDto updateSupervisorRequestDto)
        {
            if (!TryGetCurrentUserId(out var studentId))
            {
                return Unauthorized();
            }

            if (updateSupervisorRequestDto.Id == Guid.Empty ||
                updateSupervisorRequestDto.SupervisorId == Guid.Empty)
            {
                return BadRequest("Id and SupervisorId are required!");
            }

            var updatedSupervisorRequest = _supervisorRequestService.UpdateSupervisorRequest(updateSupervisorRequestDto, studentId);

            if (updatedSupervisorRequest == null)
            {
                return Conflict("The supervisor request could not be updated. It may not exist, may already be answered, or the same request already exists!");
            }

            return Ok(updatedSupervisorRequest);
        }

        // DELETE api/SupervisorRequest/{id}
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Student")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteSupervisorRequest([FromRoute] Guid id)
        {
            if (!TryGetCurrentUserId(out var studentId))
            {
                return Unauthorized();
            }

            var deletedSupervisorRequest = _supervisorRequestService.DeleteSupervisorRequest(id, studentId);

            if (deletedSupervisorRequest == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        // POST api/SupervisorRequest/{id}/accept
        [HttpPost("{id:guid}/accept")]
        [Authorize(Roles = "Supervisor")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult AcceptSupervisorRequest([FromRoute] Guid id)
        {
            if (!TryGetCurrentUserId(out var supervisorId))
            {
                return Unauthorized();
            }

            var result = _supervisorRequestService.AcceptSupervisorRequest(id, supervisorId);

            return ToActionResponse(result, "Supervisor request accepted successfully");
        }

        // POST api/SupervisorRequest/{id}/reject
        [HttpPost("{id:guid}/reject")]
        [Authorize(Roles = "Supervisor")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult RejectSupervisorRequest([FromRoute] Guid id)
        {
            if (!TryGetCurrentUserId(out var supervisorId))
            {
                return Unauthorized();
            }

            var result = _supervisorRequestService.RejectSupervisorRequest(id, supervisorId);

            return ToActionResponse(result, "Supervisor request rejected!");
        }

        // Turns the service outcome of Accept / Reject into an HTTP response.
        private IActionResult ToActionResponse(SupervisorRequestActionResult result, string successMessage)
        {
            switch (result)
            {
                case SupervisorRequestActionResult.Success:
                    return Ok(successMessage);

                case SupervisorRequestActionResult.NotFound:
                    return NotFound();

                case SupervisorRequestActionResult.Forbidden:
                    return Forbid();

                case SupervisorRequestActionResult.NotPending:
                    return Conflict("Only a pending request can be answered!");

                case SupervisorRequestActionResult.GroupNotOpen:
                    return Conflict("The group is no longer open for a supervisor!");

                case SupervisorRequestActionResult.GroupAlreadyHasSupervisor:
                    return Conflict("The group already has a supervisor!");

                case SupervisorRequestActionResult.NoCapacity:
                    return Conflict("You have no capacity left for another group!");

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