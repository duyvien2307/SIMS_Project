namespace SIMS_Project.Services
{
    public class FileLoggerService : ILoggerService
    {
        private readonly string _filePath;

        public FileLoggerService()
        {
            // Log file sẽ nằm trong thư mục gốc của project
            _filePath = "system_logs.txt";
        }

        public void Log(string message)
        {
            var logEntry = $"{DateTime.Now}: {message}{Environment.NewLine}";
            // AppendAllText tự động mở file, ghi, và đóng file
            File.AppendAllText(_filePath, logEntry);
        }
    }
}
