using System;
using System.IO;

namespace Cowain.Framework.Infrastructure
{
    /// <summary>
    /// 文件日志实现。
    ///
    /// 行为：
    /// - 每天一个文件：NewProject-yyyyMMdd.log；
    /// - 同一条日志同时写到控制台，便于开发调试；
    /// - 使用 lock 保证多线程写入安全（流程调度线程和 UI 线程都会写）。
    /// </summary>
    public sealed class FileLogService : ILogService
    {
        /// <summary>日志文件所在目录。</summary>
        private readonly string _directory;

        /// <summary>文件写入锁，避免多线程同时写同一文件。</summary>
        private readonly object _gate = new object();

        /// <summary>
        /// 创建日志服务。
        /// </summary>
        /// <param name="directory">日志目录；不存在时自动创建。</param>
        public FileLogService(string directory)
        {
            _directory = directory;
            Directory.CreateDirectory(_directory);
        }

        /// <summary>写普通信息。</summary>
        public void Info(string message)
        {
            Write("INFO", message);
        }

        /// <summary>写警告。</summary>
        public void Warn(string message)
        {
            Write("WARN", message);
        }

        /// <summary>写错误。</summary>
        public void Error(string message)
        {
            Write("ERROR", message);
        }

        /// <summary>
        /// 统一格式化并落盘。
        /// 格式：yyyy-MM-dd HH:mm:ss.fff [LEVEL] message
        /// </summary>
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
