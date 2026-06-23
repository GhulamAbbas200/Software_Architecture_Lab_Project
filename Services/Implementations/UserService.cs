using System;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LMS.Data.Repositories;
using LMS.Models;
using LMS.Services.Interfaces;
using LMS.DesignPatterns.Singleton;

namespace LMS.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IRepository<User> _userRepo;
        private readonly IRepository<Student> _studentRepo;
        private readonly IRepository<Instructor> _instructorRepo;
        private readonly CourseManagementLogger _logger;

        public UserService(
            IRepository<User> userRepo,
            IRepository<Student> studentRepo,
            IRepository<Instructor> instructorRepo)
        {
            _userRepo = userRepo;
            _studentRepo = studentRepo;
            _instructorRepo = instructorRepo;
            _logger = CourseManagementLogger.GetInstance();
        }

        public async Task<User?> ValidateUserAsync(string username, string password)
        {
            var hashed = HashPassword(password);
            var user = await _userRepo.GetAll()
                .FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower() && u.PasswordHash == hashed);

            if (user != null)
            {
                _logger.Log($"User Validated: '{username}' with Role '{user.Role}'.");
            }
            else
            {
                _logger.Log($"Validation Failed: Invalid credentials attempt for user '{username}'.");
            }
            return user;
        }

        public async Task<User?> RegisterUserAsync(string username, string password, string role)
        {
            if (await UserExistsAsync(username))
            {
                _logger.Log($"Registration Failed: Username '{username}' already exists.");
                return null;
            }

            var user = new User
            {
                Username = username,
                PasswordHash = HashPassword(password),
                Role = role
            };

            await _userRepo.AddAsync(user);
            await _userRepo.SaveChangesAsync();

            // Depending on the role, initialize corresponding Entity record
            if (role.Equals("Student", StringComparison.OrdinalIgnoreCase))
            {
                var student = new Student
                {
                    UserId = user.UserId,
                    Name = username, // Use username as initial default Name
                    Email = $"{username}@university.edu" // Use username as initial default email
                };
                await _studentRepo.AddAsync(student);
                await _studentRepo.SaveChangesAsync();
            }
            else if (role.Equals("Instructor", StringComparison.OrdinalIgnoreCase))
            {
                var instructor = new Instructor
                {
                    UserId = user.UserId,
                    Name = username,
                    Department = "Computer Science" // default department
                };
                await _instructorRepo.AddAsync(instructor);
                await _instructorRepo.SaveChangesAsync();
            }

            _logger.Log($"User Registered: '{username}' under Role '{role}'.");
            return user;
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _userRepo.GetByIdAsync(userId);
        }

        public async Task<bool> UserExistsAsync(string username)
        {
            return await _userRepo.GetAll()
                .AnyAsync(u => u.Username.ToLower() == username.ToLower());
        }

        public async Task<System.Collections.Generic.List<User>> GetAllUsersAsync()
        {
            return await _userRepo.GetAll().ToListAsync();
        }

        public async Task UpdateUserAsync(User user, string? newPassword)
        {
            var existing = await _userRepo.GetByIdAsync(user.UserId);
            if (existing != null)
            {
                existing.Username = user.Username;
                existing.Role = user.Role;
                if (!string.IsNullOrEmpty(newPassword))
                {
                    existing.PasswordHash = HashPassword(newPassword);
                }
                _userRepo.Update(existing);
                await _userRepo.SaveChangesAsync();
                _logger.Log($"User Updated: '{user.Username}' (ID {user.UserId}).");
            }
        }

        public async Task DeleteUserAsync(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user != null)
            {
                _userRepo.Delete(user);
                await _userRepo.SaveChangesAsync();
                _logger.Log($"User Deleted: '{user.Username}' (ID {userId}).");
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                var builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
