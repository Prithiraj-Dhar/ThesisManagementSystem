
using Microsoft.EntityFrameworkCore;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Domain.Enums;
using ThesisManagementSystem.Infrastructure.Persistence;


namespace ThesisManagementSystem.Infrastructure.Repositories
{
    public class MilestoneTemplateRepository : IMilestoneTemplateRepository
    {
        private readonly ThesisMangementDbContext _context;

        public MilestoneTemplateRepository(ThesisMangementDbContext context)
        {
            _context = context;
        }

        public MilestoneTemplate AddTemplate(MilestoneTemplate template)
        {
            _context.MilestoneTemplates.Add(template);
            _context.SaveChanges();

            return template;
        }

        public bool DeleteTemplate(MilestoneTemplate template)
        {
            _context.MilestoneTemplates.Remove(template);

            return _context.SaveChanges() > 0;
        }

        public MilestoneTemplate? GetTemplateById(Guid id)
        {
            return _context.MilestoneTemplates.FirstOrDefault(t => t.Id == id);
        }

        public List<MilestoneTemplate> GetTemplates(DegreeLevel? degreeLevel)
        {
            var query = _context.MilestoneTemplates
                .AsNoTracking()
                .AsQueryable();

            if (degreeLevel != null)
            {
                query = query.Where(t => t.DegreeLevel == degreeLevel);
            }

            return query
                .OrderBy(t => t.DegreeLevel)
                .ThenBy(t => t.DaysFromStart)
                .ToList();
        }

        public bool TemplateExists(DegreeLevel degreeLevel, string title, Guid? ignoreTemplateId)
        {
            var normalizedTitle = title.Trim().ToLower();

            return _context.MilestoneTemplates
                .AsNoTracking()
                .Any(t => t.DegreeLevel == degreeLevel
                          && t.Title.ToLower() == normalizedTitle
                          && (ignoreTemplateId == null || t.Id != ignoreTemplateId));
        }

        public MilestoneTemplate UpdateTemplate(MilestoneTemplate template)
        {
            _context.SaveChanges();

            return template;
        }
    }
}