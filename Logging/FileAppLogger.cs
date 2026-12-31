using System;
using System.Collections.Generic;
using System.Text;
using GameLibraryManager.Interfaces;

namespace GameLibraryManager.Logging
{
    public class FileAppLogger : IAppLogger
    {
        private readonly string _logPath;
        public FileAppLogger(string logPath) => _logPath = logPath;

        public void Log(string message)
        {
            try
            {
                File.AppendAllText(_logPath,
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {message}{Environment.NewLine}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"Warning: could not write log ({ex.Message})");
            }
        }
    }
}
