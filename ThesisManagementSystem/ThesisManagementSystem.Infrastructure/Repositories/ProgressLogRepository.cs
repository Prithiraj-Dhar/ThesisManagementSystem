using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Domain.Enums;
using ThesisManagementSystem.Infrastructure.Persistence;


namespace ThesisManagementSystem.Infrastructure.Repositories
{
    public class ProgressLogRepository : IProgressLogRepository
    {
        private readonly ThesisMangementDbContext _context;

        public ProgressLogRepository(ThesisMangementDbContext context)
        {
            _context = context;
        }

        public ProgressLog? AddProgressLog(ProgressLog progressLog)
        {
            _context.ProgressLogs.Add(progressLog);

            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                // Most likely the unique index (MilestoneId, Version): another version was saved a moment ago.
                _context.Entry(progressLog).State = EntityState.Detached;

                return null;
            }

            return progressLog;
        }

        public int GetLatestVersion(Guid milestoneId)
        {
            return _context.ProgressLogs
                .AsNoTracking()
                .Where(l => l.MilestoneId == milestoneId)
                .Max(l => (int?)l.Version) ?? 0;
        }

        public List<ProgressLog> GetPendingReviewsBySupervisorId(Guid supervisorId)
        {
            return _context.ProgressLogs
                .AsNoTracking()
                .Where(l => l.ReviewStatus == ReviewStatus.PendingReview
                            && _context.Milestones.Any(m => m.Id == l.MilestoneId
                                && _context.Groups.Any(g => g.Id == m.GroupId && g.SupervisorId == supervisorId)))
                .OrderBy(l => l.SubmittedAt)
                .ToList();
        }

        public ProgressLog? GetProgressLogById(Guid id)
        {
            return _context.ProgressLogs
                .Include(l => l.Comments)
                .FirstOrDefault(l => l.Id == id);
        }

        public List<ProgressLog> GetProgressLogsByMilestoneId(Guid milestoneId)
        {
            return _context.ProgressLogs
                .AsNoTracking()
                .Include(l => l.Comments)
                .Where(l => l.MilestoneId == milestoneId)
                .OrderByDescending(l => l.Version)
                .ToList();
        }

        public ProgressLog UpdateProgressLog(ProgressLog progressLog)
        {
            _context.SaveChanges();

            return progressLog;
        }
    }
}