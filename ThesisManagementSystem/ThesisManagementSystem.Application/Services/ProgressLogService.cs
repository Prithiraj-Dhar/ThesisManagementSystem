using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Application.Dtos;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Application.Mappings;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Domain.Enums;

namespace ThesisManagementSystem.Application.Services
{
    public class ProgressLogService : IProgressLogService
    {
        private readonly IProgressLogRepository _progressLogRepository;
        private readonly IMilestoneRepository _milestoneRepository;
        private readonly IGroupRepository _groupRepository;
        private readonly IGroupAccessService _groupAccessService;

        public ProgressLogService(
            IProgressLogRepository progressLogRepository,
            IMilestoneRepository milestoneRepository,
            IGroupRepository groupRepository,
            IGroupAccessService groupAccessService
            )
        {
            _progressLogRepository = progressLogRepository;
            _milestoneRepository = milestoneRepository;
            _groupRepository = groupRepository;
            _groupAccessService = groupAccessService;
        }

        public List<ProgressLogDto>? GetProgressLogsByMilestone(Guid milestoneId, Guid userId)
        {
            var milestone = _milestoneRepository.GetMilestoneById(milestoneId);

            if (milestone == null)
            {
                return null;
            }

            var group = _groupRepository.GetGroupById(milestone.GroupId);

            if (group == null || !_groupAccessService.CanViewGroup(group, userId))
            {
                return null;   // looks like "not found", so ids of other people's milestones are not revealed
            }

            return _progressLogRepository.GetProgressLogsByMilestoneId(milestoneId)
                    .Select(l => l.ToDto())
                    .ToList();
        }

        public ProgressLogDto? GetProgressLogById(Guid id, Guid userId)
        {
            var progressLog = _progressLogRepository.GetProgressLogById(id);

            if (progressLog == null)
            {
                return null;
            }

            var group = GetGroupOfProgressLog(progressLog);

            if (group == null || !_groupAccessService.CanViewGroup(group, userId))
            {
                return null;
            }

            return progressLog.ToDto();
        }

        public List<ProgressLogDto> GetPendingReviews(Guid supervisorId)
        {
            return _progressLogRepository.GetPendingReviewsBySupervisorId(supervisorId)
                    .Select(l => l.ToDto())
                    .ToList();
        }

        public ProgressLogOperationResult SubmitProgressLog(SubmitProgressLogDto submitProgressLogDto, Guid userId)
        {
            var milestone = _milestoneRepository.GetMilestoneById(submitProgressLogDto.MilestoneId);

            if (milestone == null)
            {
                return Fail(ProgressLogActionResult.NotFound);
            }

            var group = _groupRepository.GetGroupById(milestone.GroupId);

            if (group == null)
            {
                return Fail(ProgressLogActionResult.NotFound);
            }

            // Only a member of the group may report its progress.
            if (!_groupRepository.IsGroupMember(group.Id, userId))
            {
                return Fail(ProgressLogActionResult.Forbidden);
            }

            if (group.Status != GroupStatus.InProgress)
            {
                return Fail(ProgressLogActionResult.GroupNotInProgress);
            }

            // A reviewed milestone is finished.
            if (milestone.Status == MilestoneStatus.Reviewed)
            {
                return Fail(ProgressLogActionResult.MilestoneClosed);
            }

            if (string.IsNullOrWhiteSpace(submitProgressLogDto.Content))
            {
                return Fail(ProgressLogActionResult.InvalidInput);
            }

            string? attachmentLink = string.IsNullOrWhiteSpace(submitProgressLogDto.AttachmentLink)
                ? null
                : submitProgressLogDto.AttachmentLink.Trim();

            if (attachmentLink != null && !IsValidWebLink(attachmentLink))
            {
                return Fail(ProgressLogActionResult.InvalidInput);
            }

            // Logs are append-only: a new submission is always the next version of the milestone.
            var nextVersion = _progressLogRepository.GetLatestVersion(milestone.Id) + 1;

            var progressLog = new ProgressLog { 
                MilestoneId = milestone.Id,
                AuthorId = userId,
                Content = submitProgressLogDto.Content.Trim(),
                Version = nextVersion,
                AttachmentLink = attachmentLink
            };

            var createdProgressLog = _progressLogRepository.AddProgressLog(progressLog);

            // null means another version took this number a moment ago (unique index on milestone + version).
            if (createdProgressLog == null)
            {
                return Fail(ProgressLogActionResult.ConcurrentSubmission);
            }

            return Succeed(createdProgressLog.ToDto());
        }

        public ProgressLogOperationResult ReviewProgressLog(Guid id, ReviewProgressLogDto reviewProgressLogDto, Guid userId)
        {
            var progressLog = _progressLogRepository.GetProgressLogById(id);

            if (progressLog == null)
            {
                return Fail(ProgressLogActionResult.NotFound);
            }

            var group = GetGroupOfProgressLog(progressLog);

            if (group == null)
            {
                return Fail(ProgressLogActionResult.NotFound);
            }

            if (!_groupAccessService.CanManageGroup(group, userId))
            {
                return Fail(ProgressLogActionResult.Forbidden);
            }

            if (group.Status != GroupStatus.InProgress)
            {
                return Fail(ProgressLogActionResult.GroupNotInProgress);
            }

            // One review per log. If changes are needed, the student submits a new version.
            if (progressLog.ReviewStatus != ReviewStatus.PendingReview)
            {
                return Fail(ProgressLogActionResult.AlreadyReviewed);
            }

            if (string.IsNullOrWhiteSpace(reviewProgressLogDto.Comment))
            {
                return Fail(ProgressLogActionResult.InvalidInput);
            }

            progressLog.Review(userId, reviewProgressLogDto.Comment.Trim(), reviewProgressLogDto.NeedsRevision);

            _progressLogRepository.UpdateProgressLog(progressLog);

            return Succeed(progressLog.ToDto());
        }

        // The group that a log belongs to, reached through its milestone.
        private Group? GetGroupOfProgressLog(ProgressLog progressLog)
        {
            var milestone = _milestoneRepository.GetMilestoneById(progressLog.MilestoneId);

            if (milestone == null)
            {
                return null;
            }

            return _groupRepository.GetGroupById(milestone.GroupId);
        }

        private static bool IsValidWebLink(string link)
        {
            return Uri.TryCreate(link, UriKind.Absolute, out var uri)
                   && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }

        private static ProgressLogOperationResult Fail(ProgressLogActionResult result)
        {
            return new ProgressLogOperationResult { Result = result };
        }

        private static ProgressLogOperationResult Succeed(ProgressLogDto progressLog)
        {
            return new ProgressLogOperationResult { Result = ProgressLogActionResult.Success, ProgressLog = progressLog };
        }
    }
}