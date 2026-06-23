using System;
using System.IO;

namespace LMS.DesignPatterns.Singleton
{
    public sealed class CourseManagementLogger
    {
        private static readonly Lazy<CourseManagementLogger> _instance = 
            new Lazy<CourseManagementLogger>(() => new CourseManagementLogger());

        private readonly string _logFilePath;
        private readonly object _lockObj = new object();

        private CourseManagementLogger()
        {
            _logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lms_audit.log");
        }

        public static CourseManagementLogger GetInstance() => _instance.Value;

        public void Log(string message)
        {
            lock (_lockObj)
            {
                try
                {
                    using var writer = new StreamWriter(_logFilePath, true);
                    writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}");
                }
                catch
                {
                    // Fail-safe to avoid throwing exceptions during logging
                }
            }
        }
    }
}
