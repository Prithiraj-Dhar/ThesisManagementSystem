using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThesisManagementSystem.Application.Dtos;
using ThesisManagementSystem.Application.Interfaces;
using ThesisManagementSystem.Application.Mappings;
using ThesisManagementSystem.Domain.Entities;

namespace ThesisManagementSystem.Application.Services
{
    public class SupervisorService : ISupervisorService
    {
        private readonly ISupervisorRepository _supervisorRepository;

        public SupervisorService(
            ISupervisorRepository supervisorRepository
            )
        {
            _supervisorRepository = supervisorRepository;
        }
        public SupervisorDto? CreateSupervisor(CreateSupervisorDto createSupervisorDto)
        {
            if (string.IsNullOrWhiteSpace(createSupervisorDto.Name) ||
               string.IsNullOrWhiteSpace(createSupervisorDto.Email))
            {
                return null;
            }

            var existingSupervisor = _supervisorRepository.GetSupervisorByEmail(createSupervisorDto.Email);

            if (existingSupervisor != null)
            {
                return null;
            }


            var supervisor = new Supervisor { 
                Name = createSupervisorDto.Name,
                Email = createSupervisorDto.Email,
                Role = createSupervisorDto.Role,
                MaxGroups = createSupervisorDto.MaxGroups
            };


            var createdSupervisor = _supervisorRepository.AddSupervisor(supervisor);

            return createdSupervisor.ToDto();
        }

        public bool DeleteSupervisor(Guid id)
        {
            var supervisor = _supervisorRepository.GetSupervisorById(id);

            if (supervisor == null)
            {
                return false;
            }
            // A user's tweets can't outlive the user. Going through the tweet service
            // also removes the likes, bookmarks and retweets other users left on them.
            //foreach (var tweet in _tweetRepository.GetTweetsByUserId(id))
            //{
            //    _tweetService.DeleteTweet(tweet.Id);
            //}

            //// Neither can the user's own activity and relationships.
            //_likeRepository.DeleteLikesByUserId(id);

            return _supervisorRepository.DeleteSupervisor(supervisor);
        }

        public SupervisorDto? GetSupervisorById(Guid id)
        {
            var supervisor = _supervisorRepository.GetSupervisorById(id);

            return supervisor?.ToDto();
        }

        public List<SupervisorDto> GetSupervisors()
        {
            return _supervisorRepository.GetSupervisors()
                    .OrderBy(u => u.CreatedAt)
                    .Select(u => u.ToDto())
                    .ToList();
        }

        public SupervisorDto? UpdateSupervisor(Guid id, UpdateSupervisorDto updateSupervisorDto)
        {
            var supervisor = _supervisorRepository.GetSupervisorById(id);

            if (supervisor == null)
            {
                return null;
            }
            supervisor.UpdateName(updateSupervisorDto.Name);

            _supervisorRepository.UpdateSupervisor(supervisor);

            return supervisor.ToDto();
        }

        public bool? GetCapacity(Guid id)
        {
            var isCapacity = _supervisorRepository.HasCapacity(id);

            if (isCapacity) return true;
            else return false;
        }

        // have to change userdto to studentdto
        public List<UserDto> GetMyGroups(Guid id)
        {
            return _supervisorRepository.GetMyGroups(id)
                .OrderBy(u => u.CreatedAt)
                .Select(u => u.ToDto())
                .ToList();
        }

        public SupervisorDto? SetMaxGroups(Guid id, SetMaxGroupDto setMaxGroupDto)
        {
            var supervisor = _supervisorRepository.GetSupervisorById(id);

            if (supervisor == null)
            {
                return null;
            }

            supervisor.UpdateMaxGroups(setMaxGroupDto.MaxGroups);

            _supervisorRepository.UpdateSupervisor(supervisor);

            return supervisor.ToDto();
        }

       
    }
}
