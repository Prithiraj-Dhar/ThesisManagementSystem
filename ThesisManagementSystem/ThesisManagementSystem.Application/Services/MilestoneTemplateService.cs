
using ThesisManagementSystem.Application.Dtos;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Application.Mappings;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Application.Services
{
    public class MilestoneTemplateService : IMilestoneTemplateService
    {
        private readonly IMilestoneTemplateRepository _milestoneTemplateRepository;

        public MilestoneTemplateService(
            IMilestoneTemplateRepository milestoneTemplateRepository
            )
        {
            _milestoneTemplateRepository = milestoneTemplateRepository;
        }

        public List<MilestoneTemplateDto> GetTemplates(DegreeLevel? degreeLevel)
        {
            return _milestoneTemplateRepository.GetTemplates(degreeLevel)
                    .Select(t => t.ToDto())
                    .ToList();
        }

        public MilestoneTemplateDto? GetTemplateById(Guid id)
        {
            var template = _milestoneTemplateRepository.GetTemplateById(id);

            return template?.ToDto();
        }

        public MilestoneTemplateOperationResult CreateTemplate(CreateMilestoneTemplateDto createMilestoneTemplateDto)
        {
            if (string.IsNullOrWhiteSpace(createMilestoneTemplateDto.Title) ||
                createMilestoneTemplateDto.DaysFromStart < 0)
            {
                return Fail(MilestoneTemplateActionResult.InvalidInput);
            }

            var title = createMilestoneTemplateDto.Title.Trim();

            // One title can appear only once per degree level.
            if (_milestoneTemplateRepository.TemplateExists(createMilestoneTemplateDto.DegreeLevel, title, null))
            {
                return Fail(MilestoneTemplateActionResult.Duplicate);
            }

            var template = new MilestoneTemplate {
                DegreeLevel = createMilestoneTemplateDto.DegreeLevel,
                Title = title,
                Type = createMilestoneTemplateDto.Type,
                DaysFromStart = createMilestoneTemplateDto.DaysFromStart
            };

            var createdTemplate = _milestoneTemplateRepository.AddTemplate(template);

            return Succeed(createdTemplate.ToDto());
        }

        public MilestoneTemplateOperationResult UpdateTemplate(Guid id, UpdateMilestoneTemplateDto updateMilestoneTemplateDto)
        {
            var template = _milestoneTemplateRepository.GetTemplateById(id);

            if (template == null)
            {
                return Fail(MilestoneTemplateActionResult.NotFound);
            }

            if (string.IsNullOrWhiteSpace(updateMilestoneTemplateDto.Title) ||
                updateMilestoneTemplateDto.DaysFromStart < 0)
            {
                return Fail(MilestoneTemplateActionResult.InvalidInput);
            }

            var title = updateMilestoneTemplateDto.Title.Trim();

            // The template itself is ignored, so saving it with the same title is not a duplicate.
            if (_milestoneTemplateRepository.TemplateExists(template.DegreeLevel, title, template.Id))
            {
                return Fail(MilestoneTemplateActionResult.Duplicate);
            }

            template.UpdateDetails(title, updateMilestoneTemplateDto.Type, updateMilestoneTemplateDto.DaysFromStart);

            _milestoneTemplateRepository.UpdateTemplate(template);

            return Succeed(template.ToDto());
        }

        public MilestoneTemplateActionResult DeleteTemplate(Guid id)
        {
            var template = _milestoneTemplateRepository.GetTemplateById(id);

            if (template == null)
            {
                return MilestoneTemplateActionResult.NotFound;
            }

            var isDeleted = _milestoneTemplateRepository.DeleteTemplate(template);

            return isDeleted ? MilestoneTemplateActionResult.Success : MilestoneTemplateActionResult.NotFound;
        }

        private static MilestoneTemplateOperationResult Fail(MilestoneTemplateActionResult result)
        {
            return new MilestoneTemplateOperationResult { Result = result };
        }

        private static MilestoneTemplateOperationResult Succeed(MilestoneTemplateDto template)
        {
            return new MilestoneTemplateOperationResult { Result = MilestoneTemplateActionResult.Success, Template = template };
        }
    }
}