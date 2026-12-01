using System;
using System.IO;

namespace Cowain.Framework.Infrastructure
{
    public sealed class FileLogService : ILogService
    {
        private readonly string _directory;
        private readonly object _gate = new object();

        public FileLogService(string directory)
        {
            _directory = directory;
            Directory.CreateDirectory(_directory);
        }

        public void Info(string message)
        {
            Write("INFO", message);
        }

        public void Warn(string message)
        {
            Write("WARN", message);
        }

        public void Error(string message)
        {
            Write("ERROR", message);
        }

        private void Write(string level, string message)
        {
            string line = string.Format(
                "{0:yyyy-MM-dd HH:mm:ss.fff} [{1}] {2}",
                DateTime.Now, level, message);

            lock (_gate)
            {
                string file = Path.Combine(_directory, "NewProject-" + DateTime.Now.ToString("yyyyMMdd") + ".log");
                File.AppendAllText(file, line + Environment.NewLine);
            }

            Console.WriteLine(line);
        }
    }
}
