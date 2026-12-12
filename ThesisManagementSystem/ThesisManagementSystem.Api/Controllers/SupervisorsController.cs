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
    public class SupervisorsController : ControllerBase
    {
        private readonly ISupervisorService _supervisorService;

        public SupervisorsController(ISupervisorService supervisorService)
        {
            _supervisorService = supervisorService;
        }


        // GET /api/supervisors
        [HttpGet]
        [ProducesResponseType(typeof(List<SupervisorDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult GetSupervisors()
        {
            return Ok(_supervisorService.GetSupervisors());
        }

        // POST /api/supervisors
        // NOTE: the service must set the role to Supervisor itself and ignore any role sent by the client.
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(SupervisorDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult CreateSupervisor(
            [FromBody] CreateSupervisorDto createSupervisorDto)
        {
            var createdSupervisor = _supervisorService.CreateSupervisor(createSupervisorDto);

            if (createdSupervisor is null)
            {
                return Conflict(
                    $"A Supervisor with email '{createSupervisorDto.Email}' already exists.");
            }

            return CreatedAtAction(
                nameof(GetSupervisorById),
                new { id = createdSupervisor.Id },
                createdSupervisor);
        }

        // PUT /api/supervisors/{id}
        // A supervisor can update only their own profile. An admin can update anyone.
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(SupervisorDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult UpdateSupervisor(
            [FromRoute] Guid id,
            [FromBody] UpdateSupervisorDto updateSupervisorDto)
        {
            if (!TryGetCurrentUserId(out var currentUserId))
            {
                return Unauthorized();
            }

            if (currentUserId != id && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            var supervisor = _supervisorService.UpdateSupervisor(id, updateSupervisorDto);

            if (supervisor == null)
            {
                return NotFound();
            }

            return Ok(supervisor);
        }

        // GET /api/supervisors/{id}
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(SupervisorDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetSupervisorById([FromRoute] Guid id)
        {
            var supervisor = _supervisorService.GetSupervisorById(id);

            if (supervisor == null)
            {
                return NotFound();
            }

            return Ok(supervisor);
        }

        // DELETE /api/supervisors/{id}
        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteSupervisor([FromRoute] Guid id)
        {
            var isDeleted = _supervisorService.DeleteSupervisor(id);

            if (!isDeleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        // GET /api/supervisors/{id}/capacity
        [HttpGet("{id:guid}/capacity")]
        [ProducesResponseType(typeof(SupervisorCapacityDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetCapacity(
            [FromRoute] Guid id)
        {
            var capacity = _supervisorService.GetCapacity(id);

            if (capacity == null)
            {
                return NotFound();
            }

            return Ok(capacity);
        }

        // GET /api/supervisors/me/groups
        // The supervisor id comes from the JWT, never from the URL, so nobody can ask for another supervisor's groups.
        [HttpGet("me/groups")]
        [Authorize(Roles = "Supervisor")]
        [ProducesResponseType(typeof(List<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public IActionResult GetMyGroups()
        {
            if (!TryGetCurrentUserId(out var currentUserId))
            {
                return Unauthorized();
            }

            return Ok(_supervisorService.GetMyGroups(currentUserId));
        }

        // PUT /api/supervisors/{id}/max-groups
        [HttpPut("{id:guid}/max-groups")]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(SupervisorDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult SetMaxGroups([FromRoute] Guid id,
            [FromBody] SetMaxGroupDto setMaxGroupDto)
        {
            var supervisor = _supervisorService.SetMaxGroups(id, setMaxGroupDto);

            if (supervisor == null)
            {
                return NotFound();
            }

            return Ok(supervisor);
        }

        // Reads the user id from the JWT. Works whether or not the "sub" claim was mapped to NameIdentifier.
        private bool TryGetCurrentUserId(out Guid userId)
        {
            var value = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");

            return Guid.TryParse(value, out userId);
        }
    }
}