using Microsoft.EntityFrameworkCore;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Domain.Enums;
using ThesisManagementSystem.Infrastructure.Persistence;  // adjust to the namespace of your AppDbContext

namespace ThesisManagementSystem.Infrastructure.Repositories
{
    public class MilestoneRepository : IMilestoneRepository
    {
        private readonly ThesisMangementDbContext _context;

        public MilestoneRepository(ThesisMangementDbContext context)
        {
            _context = context;
        }

        public Milestone AddMilestone(Milestone milestone)
        {
            _context.Milestones.Add(milestone);
            _context.SaveChanges();

            return milestone;
        }

        public void AddMilestones(List<Milestone> milestones)
        {
            _context.Milestones.AddRange(milestones);
        }

        public bool DeleteMilestone(Milestone milestone)
        {
            _context.Milestones.Remove(milestone);

            return _context.SaveChanges() > 0;
        }

        public List<Milestone> GetLateMilestones()
        {
            return _context.Milestones
                .AsNoTracking()
                .Where(m => m.Status == MilestoneStatus.Late)
                .OrderBy(m => m.DueDate)
                .ToList();
        }

        public Milestone? GetMilestoneById(Guid id)
        {
            return _context.Milestones.FirstOrDefault(m => m.Id == id);
        }

        public List<Milestone> GetMilestonesByGroupId(Guid groupId)
        {
            return _context.Milestones
                .AsNoTracking()
                .Where(m => m.GroupId == groupId)
                .OrderBy(m => m.DueDate)
                .ToList();
        }

        public List<MilestoneTemplate> GetTemplatesByDegreeLevel(DegreeLevel degreeLevel)
        {
            return _context.MilestoneTemplates
                .Where(t => t.DegreeLevel == degreeLevel)
                .OrderBy(t => t.DaysFromStart)
                .ToList();
        }

        public List<Milestone> GetUpcomingMilestonesByStudentId(Guid studentId, DateTime now)
        {
            return _context.Milestones
                .AsNoTracking()
                .Where(m => m.Status == MilestoneStatus.Pending
                            && m.DueDate >= now
                            && _context.GroupMemberships.Any(gm => gm.GroupId == m.GroupId && gm.StudentId == studentId))
                .OrderBy(m => m.DueDate)
                .ToList();
        }

        public Milestone UpdateMilestone(Milestone milestone)
        {
            _context.SaveChanges();

            return milestone;
        }
    }
}