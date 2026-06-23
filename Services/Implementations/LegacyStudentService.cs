using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LMS.Models;
using LMS.Services.Interfaces;
using LMS.DesignPatterns.Adapter;
using LMS.DesignPatterns.Singleton;
using LMS.Data.Repositories;

namespace LMS.Services.Implementations
{
    public class LegacyStudentService : ILegacyStudentService
    {
        private readonly IRepository<Student> _studentRepo;
        private readonly IUserService _userService;
        private readonly CourseManagementLogger _logger;

        // Simulated legacy datasource
        private static readonly List<LegacyStudent> _legacyStudents = new()
        {
            new LegacyStudent { Std_ID = 901, Std_Name = "John Doe (Legacy)", Std_Email = "john.doe@legacy.edu" },
            new LegacyStudent { Std_ID = 902, Std_Name = "Jane Smith (Legacy)", Std_Email = "jane.smith@legacy.edu" },
            new LegacyStudent { Std_ID = 903, Std_Name = "Alice Cooper (Legacy)", Std_Email = "alice.cooper@legacy.edu" },
            new LegacyStudent { Std_ID = 904, Std_Name = "Muhammad Ali (Legacy)", Std_Email = "muhammad.ali@legacy.edu" },
            new LegacyStudent { Std_ID = 905, Std_Name = "Sara Ahmed (Legacy)", Std_Email = "sara.ahmed@legacy.edu" },
            new LegacyStudent { Std_ID = 906, Std_Name = "Hassan Raza (Legacy)", Std_Email = "hassan.raza@legacy.edu" },
            new LegacyStudent { Std_ID = 907, Std_Name = "Fatima Khan (Legacy)", Std_Email = "fatima.khan@legacy.edu" },
            new LegacyStudent { Std_ID = 908, Std_Name = "Omar Farooq (Legacy)", Std_Email = "omar.farooq@legacy.edu" },
            new LegacyStudent { Std_ID = 909, Std_Name = "Ayesha Malik (Legacy)", Std_Email = "ayesha.malik@legacy.edu" },
            new LegacyStudent { Std_ID = 910, Std_Name = "Bilal Hussain (Legacy)", Std_Email = "bilal.hussain@legacy.edu" },
            new LegacyStudent { Std_ID = 911, Std_Name = "Zainab Tariq (Legacy)", Std_Email = "zainab.tariq@legacy.edu" },
            new LegacyStudent { Std_ID = 912, Std_Name = "Usman Ghani (Legacy)", Std_Email = "usman.ghani@legacy.edu" },
            new LegacyStudent { Std_ID = 913, Std_Name = "Hira Nawaz (Legacy)", Std_Email = "hira.nawaz@legacy.edu" },
            new LegacyStudent { Std_ID = 914, Std_Name = "Ahmed Siddiqui (Legacy)", Std_Email = "ahmed.siddiqui@legacy.edu" },
            new LegacyStudent { Std_ID = 915, Std_Name = "Maryam Iqbal (Legacy)", Std_Email = "maryam.iqbal@legacy.edu" },
            new LegacyStudent { Std_ID = 916, Std_Name = "Kashif Mehmood (Legacy)", Std_Email = "kashif.mehmood@legacy.edu" },
            new LegacyStudent { Std_ID = 917, Std_Name = "Nadia Aslam (Legacy)", Std_Email = "nadia.aslam@legacy.edu" },
            new LegacyStudent { Std_ID = 918, Std_Name = "Rizwan Shah (Legacy)", Std_Email = "rizwan.shah@legacy.edu" },
            new LegacyStudent { Std_ID = 919, Std_Name = "Sana Yousuf (Legacy)", Std_Email = "sana.yousuf@legacy.edu" },
            new LegacyStudent { Std_ID = 920, Std_Name = "Tariq Jameel (Legacy)", Std_Email = "tariq.jameel@legacy.edu" },
            new LegacyStudent { Std_ID = 921, Std_Name = "Rabia Zahid (Legacy)", Std_Email = "rabia.zahid@legacy.edu" },
            new LegacyStudent { Std_ID = 922, Std_Name = "Imran Abbas (Legacy)", Std_Email = "imran.abbas@legacy.edu" },
            new LegacyStudent { Std_ID = 923, Std_Name = "Mehwish Hayat (Legacy)", Std_Email = "mehwish.hayat@legacy.edu" }
        };

        public LegacyStudentService(IRepository<Student> studentRepo, IUserService userService)
        {
            _studentRepo = studentRepo;
            _userService = userService;
            _logger = CourseManagementLogger.GetInstance();
        }

        public Task<List<LegacyStudent>> GetLegacyStudentsAsync()
        {
            // Filter out already migrated students by checking emails
            var activeStudentEmails = _studentRepo.GetAll().Select(s => s.Email).ToList();
            var nonMigrated = _legacyStudents
                .Where(ls => !activeStudentEmails.Contains(ls.Std_Email, StringComparer.OrdinalIgnoreCase))
                .ToList();

            return Task.FromResult(nonMigrated);
        }

        public async Task<bool> MigrateStudentAsync(int legacyId)
        {
            var legacyStudent = _legacyStudents.FirstOrDefault(s => s.Std_ID == legacyId);
            if (legacyStudent == null)
            {
                _logger.Log($"Migration Failed: Legacy Student ID {legacyId} not found in legacy system.");
                return false;
            }

            // Check if already migrated
            var alreadyExists = await _studentRepo.GetAll().AnyAsync(s => s.Email == legacyStudent.Std_Email);
            if (alreadyExists)
            {
                _logger.Log($"Migration Skipped: Student '{legacyStudent.Std_Name}' is already migrated.");
                return false;
            }

            // Create new User account for the migrated student
            string username = legacyStudent.Std_Name.Replace(" ", "").Replace("(Legacy)", "").ToLower();
            string defaultPassword = "ChangeMe123!"; // Simple default password for migrated users
            
            var user = await _userService.RegisterUserAsync(username, defaultPassword, "Student");
            if (user == null)
            {
                _logger.Log($"Migration Failed: User creation failed for '{username}'.");
                return false;
            }

            // Retrieve the auto-created Student profile created by RegisterUserAsync
            var existingStudent = await _studentRepo.GetAll().FirstOrDefaultAsync(s => s.UserId == user.UserId);
            if (existingStudent != null)
            {
                // Use the Adapter Pattern to bridge legacy structure to modern Student model
                var adapter = new StudentAdapter(legacyStudent);
                var adaptedStudent = adapter.GetStudent();

                // Update fields
                existingStudent.Name = adaptedStudent.Name;
                existingStudent.Email = adaptedStudent.Email;

                _studentRepo.Update(existingStudent);
                await _studentRepo.SaveChangesAsync();

                _logger.Log($"Migration SUCCESS: Legacy Student ID {legacyId} ('{legacyStudent.Std_Name}') migrated. Modern Student ID is {existingStudent.StudentId}, username: '{username}'.");
                return true;
            }

            _logger.Log($"Migration Failed: Modern Student record not auto-created for '{username}'.");
            return false;
        }
    }
}
