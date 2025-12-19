using System;
using System.IO;
using System.Threading.Tasks;

namespace parserCbRf.Services
{
    public class LoggerService : ILoggerService
    {
        private readonly string _logDirectory = "logs";
        private readonly string _errorLogFile = "error_log.txt";

        public LoggerService()
        {
            if (!Directory.Exists(_logDirectory))
            {
                Directory.CreateDirectory(_logDirectory);
            }
        }

        public async Task LogErrorAsync(string error)
        {
            try
            {
                var errorMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {error}{Environment.NewLine}";
                File.AppendAllText(Path.Combine(_logDirectory, _errorLogFile), errorMessage);
                await Task.CompletedTask;
            }
            catch
            {
                
            }
        }
    }
}