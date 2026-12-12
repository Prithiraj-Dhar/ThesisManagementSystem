using Microsoft.AspNetCore.Identity;
using ThesisManagementSystem.Application.Dtos;
using ThesisManagementSystem.Application.Interfaces;

namespace ThesisManagementSystem.Infrastructure.Auth
{
    public class PasswordHasher : IPasswordHasher
    {
        private PasswordHasher<UserDto> _passwordHasher = new PasswordHasher<UserDto>();
        public string Hash(UserDto user, string password)
        {
            return _passwordHasher.HashPassword(user, password);
        }

        public bool VerifyPassword(UserDto user, string password, string passwordHash)
        {
            // verify password
            var result = _passwordHasher.VerifyHashedPassword(user, passwordHash, password);

            if (result == PasswordVerificationResult.Success)
            {
                return true;
            }

            return false;
        }
    }
}
