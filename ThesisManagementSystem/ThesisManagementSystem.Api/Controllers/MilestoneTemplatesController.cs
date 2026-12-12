using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ThesisManagementSystem.Application.Dtos;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class MilestoneTemplatesController : ControllerBase
    {
        private readonly IMilestoneTemplateService _milestoneTemplateService;

        public MilestoneTemplatesController(IMilestoneTemplateService milestoneTemplateService)
        {
            _milestoneTemplateService = milestoneTemplateService;
        }

        // GET api/MilestoneTemplates?degreeLevel=BSc
        [HttpGet]
        [ProducesResponseType(typeof(List<MilestoneTemplateDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public IActionResult GetTemplates([FromQuery] DegreeLevel? degreeLevel)
        {
            return Ok(_milestoneTemplateService.GetTemplates(degreeLevel));
        }

        // GET api/MilestoneTemplates/{id}
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(MilestoneTemplateDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetTemplateById([FromRoute] Guid id)
        {
            var template = _milestoneTemplateService.GetTemplateById(id);

            if (template == null)
            {
                return NotFound();
            }

            return Ok(template);
        }

        // POST api/MilestoneTemplates
        [HttpPost]
        [ProducesResponseType(typeof(MilestoneTemplateDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult CreateTemplate([FromBody] CreateMilestoneTemplateDto createMilestoneTemplateDto)
        {
            var operation = _milestoneTemplateService.CreateTemplate(createMilestoneTemplateDto);

            if (operation.Result != MilestoneTemplateActionResult.Success || operation.Template == null)
            {
                return ToActionResponse(operation.Result, string.Empty);
            }

            return CreatedAtAction(nameof(GetTemplateById), new { id = operation.Template.Id }, operation.Template);
        }

        // PUT api/MilestoneTemplates/{id}
        // The degree level cannot be changed. Delete the template and create a new one instead.
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(MilestoneTemplateDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public IActionResult UpdateTemplate(
            [FromRoute] Guid id,
            [FromBody] UpdateMilestoneTemplateDto updateMilestoneTemplateDto)
        {
            var operation = _milestoneTemplateService.UpdateTemplate(id, updateMilestoneTemplateDto);

            if (operation.Result != MilestoneTemplateActionResult.Success || operation.Template == null)
            {
                return ToActionResponse(operation.Result, string.Empty);
            }

            return Ok(operation.Template);
        }

        // DELETE api/MilestoneTemplates/{id}
        // Milestones that were already created from this template are not affected.
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult DeleteTemplate([FromRoute] Guid id)
        {
            var result = _milestoneTemplateService.DeleteTemplate(id);

            return ToActionResponse(result, "Milestone template deleted successfully");
        }

        // Turns the service outcome into an HTTP response.
        private IActionResult ToActionResponse(MilestoneTemplateActionResult result, string successMessage)
        {
            switch (result)
            {
                case MilestoneTemplateActionResult.Success:
                    return Ok(successMessage);

                case MilestoneTemplateActionResult.NotFound:
                    return NotFound();

                case MilestoneTemplateActionResult.Duplicate:
                    return Conflict("A template with this title already exists for this degree level!");

                case MilestoneTemplateActionResult.InvalidInput:
                    return BadRequest("The title is required and the days from start cannot be negative!");

                default:
                    return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }
    }
}