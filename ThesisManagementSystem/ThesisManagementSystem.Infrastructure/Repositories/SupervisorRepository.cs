using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Domain.Entities;
using ThesisManagementSystem.Infrastructure.Persistence;

namespace ThesisManagementSystem.Infrastructure.Repositories
{
    public class SupervisorRepository : ISupervisorRepository
    {
        private readonly ThesisMangementDbContext _context;

        public SupervisorRepository(ThesisMangementDbContext context)
        {
            _context = context;
        }

        public Supervisor AddSupervisor(Supervisor supervisor)
        {

            _context.Supervisors.Add(supervisor);
            _context.SaveChanges();

            return supervisor;
        }

        public Supervisor UpdateSupervisor(Supervisor supervisor)
        {

            _context.Supervisors.Update(supervisor);
            _context.SaveChanges();

            return supervisor;
        }


        public Supervisor? GetSupervisorByID(Guid id)
        {
            return _context.Supervisors.SingleOrDefault(s => s.Id == id);
        }

        public List<Supervisor> GetSupervisors()
        {
            return _context.Supervisors.ToList();
        }

     

        public Supervisor? GetSupervisorByEmail(string email)
        {
            return _context.Supervisors.SingleOrDefault(u => u.Email == email);
        }

        public bool DeleteSupervisor(Supervisor supervisor)
        {
            _context.Supervisors.Remove(supervisor);
            _context.SaveChanges();
            return true;
        }

        public Supervisor? GetSupervisorById(Guid id)
        {
            return _context.Supervisors.SingleOrDefault(u => u.Id == id);
        }


        public bool HasCapacity(Guid id)
        {
            return _context.Supervisors.Any(s => s.Id == id && s.CurrentGroupCount < s.MaxGroups);
        }

        public List<Student> GetMyGroups(Guid id)
        {
            return _context.Students.Where(s => s.SupervisorId == id).ToList();
        }

    }
}
