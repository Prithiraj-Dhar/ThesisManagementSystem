using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Infrastructure.Persistence;


namespace ThesisManagementSystem.Infrastructure.Repositories
{
    public class ProjectTagRepository : IProjectTagRepository
    {
        private readonly ThesisMangementDbContext _context;

        public ProjectTagRepository(ThesisMangementDbContext context)
        {
            _context = context;
        }

        public ProjectTag? AddTag(ProjectTag tag)
        {
            _context.ProjectTags.Add(tag);

            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                // Most likely the unique index on the tag name: the same name was saved a moment ago.
                _context.Entry(tag).State = EntityState.Detached;

                return null;
            }

            return tag;
        }

        public GroupTag? AddGroupTag(GroupTag groupTag)
        {
            _context.GroupTags.Add(groupTag);

            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                // Most likely the primary key (GroupId, ProjectTagId): the group got this tag a moment ago.
                _context.Entry(groupTag).State = EntityState.Detached;

                return null;
            }

            return groupTag;
        }

        public int CountGroupTags(Guid groupId)
        {
            return _context.GroupTags
                .AsNoTracking()
                .Count(gt => gt.GroupId == groupId);
        }

        public bool DeleteTag(ProjectTag tag)
        {
            _context.ProjectTags.Remove(tag);

            return _context.SaveChanges() > 0;
        }

        public ProjectTag? GetTagById(Guid id)
        {
            return _context.ProjectTags.FirstOrDefault(t => t.Id == id);
        }

        public List<ProjectTag> GetTags(string? search)
        {
            var query = _context.ProjectTags
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var normalizedSearch = search.Trim().ToLower();

                query = query.Where(t => t.Name.ToLower().Contains(normalizedSearch));
            }

            return query
                .OrderBy(t => t.Name)
                .ToList();
        }

        public List<ProjectTag> GetTagsByGroupId(Guid groupId)
        {
            return (from groupTag in _context.GroupTags.AsNoTracking()
                    join tag in _context.ProjectTags.AsNoTracking() on groupTag.ProjectTagId equals tag.Id
                    where groupTag.GroupId == groupId
                    orderby tag.Name
                    select tag).ToList();
        }

        public bool IsGroupTagged(Guid groupId, Guid tagId)
        {
            return _context.GroupTags
                .AsNoTracking()
                .Any(gt => gt.GroupId == groupId && gt.ProjectTagId == tagId);
        }

        public bool IsTagInUse(Guid tagId)
        {
            return _context.GroupTags
                .AsNoTracking()
                .Any(gt => gt.ProjectTagId == tagId);
        }

        public bool RemoveGroupTag(Guid groupId, Guid tagId)
        {
            var groupTag = _context.GroupTags
                .FirstOrDefault(gt => gt.GroupId == groupId && gt.ProjectTagId == tagId);

            if (groupTag == null)
            {
                return false;
            }

            _context.GroupTags.Remove(groupTag);

            return _context.SaveChanges() > 0;
        }

        public bool TagNameExists(string name, Guid? ignoreTagId)
        {
            var normalizedName = name.Trim().ToLower();

            return _context.ProjectTags
                .AsNoTracking()
                .Any(t => t.Name.ToLower() == normalizedName
                          && (ignoreTagId == null || t.Id != ignoreTagId));
        }

        public ProjectTag UpdateTag(ProjectTag tag)
        {
            _context.SaveChanges();

            return tag;
        }
    }
}