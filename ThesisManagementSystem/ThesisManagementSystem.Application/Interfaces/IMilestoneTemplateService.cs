using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Application.Dtos;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Application.Interfaces
{
    public interface IMilestoneTemplateService
    {
        // All templates, or only those of one degree level. Ordered by degree level, then by days from start.
        List<MilestoneTemplateDto> GetTemplates(DegreeLevel? degreeLevel);

        MilestoneTemplateDto? GetTemplateById(Guid id);

        // Fails when the title is empty, the days are negative, or the degree level already has a template with this title.
        MilestoneTemplateOperationResult CreateTemplate(CreateMilestoneTemplateDto createMilestoneTemplateDto);

        // The degree level never changes. Fails with the same rules as Create, or when the template does not exist.
        MilestoneTemplateOperationResult UpdateTemplate(Guid id, UpdateMilestoneTemplateDto updateMilestoneTemplateDto);

        MilestoneTemplateActionResult DeleteTemplate(Guid id);
    }
}