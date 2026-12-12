using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Application.Interfaces
{
    public interface IMilestoneTemplateRepository
    {
        // Tracked, because the service changes it afterwards.
        MilestoneTemplate? GetTemplateById(Guid id);

        // Ordered by degree level, then by days from start.
        List<MilestoneTemplate> GetTemplates(DegreeLevel? degreeLevel);

        // True when the degree level already has a template with this title (case-insensitive).
        // ignoreTemplateId excludes one template, so an update does not clash with itself.
        bool TemplateExists(DegreeLevel degreeLevel, string title, Guid? ignoreTemplateId);

        MilestoneTemplate AddTemplate(MilestoneTemplate template);

        MilestoneTemplate UpdateTemplate(MilestoneTemplate template);

        bool DeleteTemplate(MilestoneTemplate template);
    }
}