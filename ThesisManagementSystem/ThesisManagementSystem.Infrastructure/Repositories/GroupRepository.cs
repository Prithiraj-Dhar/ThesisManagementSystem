using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ThesisManagementSystem.Application.Dtos;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Domain.Enums;
using ThesisManagementSystem.Infrastructure.Persistence;


namespace ThesisManagementSystem.Infrastructure.Repositories
{
    public class GroupRepository : IGroupRepository
    {
        private readonly ThesisMangementDbContext _context;

        public GroupRepository(ThesisMangementDbContext context)
        {
            _context = context;
        }

        public Group AddGroup(Group group)
        {
            _context.Groups.Add(group);
            _context.SaveChanges();

            return group;
        }

        public Group? GetGroupById(Guid id)
        {
            return _context.Groups.FirstOrDefault(g => g.Id == id);
        }

        public Group? GetGroupWithMembersById(Guid id)
        {
            return _context.Groups
                .Include(g => g.Memberships)
                .FirstOrDefault(g => g.Id == id);
        }

        public List<Group> GetGroups(GroupStatus? status, DegreeLevel? degreeLevel)
        {
            var query = _context.Groups
                .Include(g => g.Memberships)
                .AsQueryable();

            if (status != null)
            {
                query = query.Where(g => g.Status == status);
            }

            if (degreeLevel != null)
            {
                query = query.Where(g => g.DegreeLevel == degreeLevel);
            }

            return query.ToList();
        }

        public List<Group> GetGroupsByStudentId(Guid studentId)
        {
            return _context.Groups
                .Include(g => g.Memberships)
                .Where(g => g.Memberships.Any(m => m.StudentId == studentId))
                .ToList();
        }

        public List<GroupMemberDto> GetGroupMembers(Guid groupId)
        {
            return (from membership in _context.GroupMemberships.AsNoTracking()
                    join user in _context.Users.AsNoTracking() on membership.StudentId equals user.Id
                    where membership.GroupId == groupId
                    orderby membership.JoinedAt
                    select new GroupMemberDto
                    {
                        StudentId = user.Id,
                        Name = user.Name,
                        Email = user.Email,
                        JoinedAt = membership.JoinedAt
                    }).ToList();
        }

        public bool IsGroupMember(Guid groupId, Guid studentId)
        {
            return _context.GroupMemberships
                .AsNoTracking()
                .Any(m => m.GroupId == groupId && m.StudentId == studentId);
        }

        public bool IsStudentInActiveGroup(Guid studentId)
        {
            return _context.Groups
                .AsNoTracking()
                .Any(g => g.Status != GroupStatus.Rejected
                          && g.Status != GroupStatus.Completed
                          && g.Memberships.Any(m => m.StudentId == studentId));
        }

        public Group UpdateGroup(Group group)
        {
            _context.SaveChanges();

            return group;
        }
    }
}